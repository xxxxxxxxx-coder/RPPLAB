using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Lab05;

public class Form1 : Form
{
    private readonly ComboBox variant=CreateCombo("А — прямоугольник и кривые","Б — дуга и многоугольник","В — прямоугольники и сектор","Г — эллипс и линии");
    private readonly ComboBox picker=CreateCombo("1 — ListBox","2 — ComboBox","3 — GroupBox","4 — Panel");
    private readonly string[] modes=Enum.GetNames(typeof(PictureBoxSizeMode));
    private readonly PictureBox picture=new PictureBox{Width=180,Height=165,BorderStyle=BorderStyle.FixedSingle};
    private readonly PictureBox resource=new PictureBox{Width=96,Height=70,SizeMode=PictureBoxSizeMode.Zoom};
    private readonly FlowLayoutPanel modeSlot=new FlowLayoutPanel{AutoSize=true};
    private readonly PreviewPanel preview=new PreviewPanel{Width=180,Height=165,BorderStyle=BorderStyle.FixedSingle};
    private readonly CheckBox grayscale=new CheckBox{Text="Чёрно-белое изображение",AutoSize=true};
    private Image? image;
    private Bitmap? modified;
    private Color ink=Color.FromArgb(33,97,140);
    private Font? outputFont;
    private Point? mark;

    public Form1()
    {
        Text="ЛР № 5. Графика GDI+";
        ClientSize=new Size(1050,660); MinimumSize=new Size(950,620);
        DoubleBuffered=true; BackColor=Color.White; Font=new Font("Segoe UI",10);
        variant.Width=240; picker.Width=135;
        var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=82,Padding=new Padding(8),WrapContents=true};
        bar.Controls.AddRange(new Control[]{variant,MakeButton("Цвет",ChooseColor),MakeButton("Шрифт",ChooseFont),MakeButton("Открыть изображение",OpenImage),grayscale,
            new Label{Text="Режим PictureBox",AutoSize=true,Margin=new Padding(8)},picker});
        var side=new FlowLayoutPanel{Dock=DockStyle.Right,Width=205,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(6)};
        side.Controls.AddRange(new Control[]{modeSlot,picture,new Label{Text="Поверхность DrawImage",AutoSize=true},preview,resource});
        Controls.Add(side); Controls.Add(bar);
        using(var stream=typeof(Form1).Assembly.GetManifestResourceStream("Lab05.Artwork.png")!)
        using(var bitmap=new Bitmap(stream)) resource.Image=new Bitmap(bitmap);
        picker.SelectedIndexChanged+=(_,__)=>BuildModePicker();
        variant.SelectedIndexChanged+=(_,__)=>Invalidate();
        grayscale.CheckedChanged+=(_,__)=>RefreshBitmap();
        preview.Paint+=(_,e)=> {
            if(picture.Image is Image im) e.Graphics.DrawImage(im,new Rectangle(4,4,preview.Width-8,preview.Height-8));
        };
        MouseClick+=(_,e)=>{ if(e.Button==MouseButtons.Left && e.Y>=bar.Bottom){ mark=e.Location; Invalidate(); } };
        Resize+=(_,__)=>Invalidate();
        BuildModePicker();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g=e.Graphics;
        g.SmoothingMode=SmoothingMode.AntiAlias;
        using var pen=new Pen(ink,4);
        using var gradient=new LinearGradientBrush(new Rectangle(40,130,370,200),Color.FromArgb(220,239,252),ink,30);
        using var text=new SolidBrush(ink);
        Font labelFont=outputFont??Font;
        Point[] points={new Point(295,170),new Point(425,135),new Point(500,220),new Point(400,260),new Point(310,235)};
        switch(variant.SelectedIndex)
        {
            case 0:
                pen.DashStyle=DashStyle.DashDot;
                g.FillRectangle(gradient,45,140,180,105); g.DrawRectangle(pen,45,140,180,105);
                g.FillClosedCurve(gradient,points); g.DrawClosedCurve(pen,points);
                g.DrawBezier(pen,new Point(62,348),new Point(185,230),new Point(295,472),new Point(445,300));
                g.DrawString("Прямоугольник и замкнутая кривая\nКривая Безье",labelFont,text,55,385); break;
            case 1:
                pen.DashPattern=new float[]{4,2,1,2};
                g.DrawArc(pen,45,140,180,105,15,280);
                g.FillPolygon(gradient,points); g.DrawPolygon(pen,points);
                g.DrawCurve(pen,new[]{new Point(55,335),new Point(155,278),new Point(260,358),new Point(415,306)});
                g.DrawString("Дуга, кривая и многоугольник",labelFont,text,55,385); break;
            case 2:
                pen.CompoundArray=new float[]{0,.25f,.75f,1};
                g.DrawRectangles(pen,new[]{new Rectangle(45,140,110,85),new Rectangle(110,168,115,80)});
                g.FillPie(gradient,301,128,170,138,20,270); g.DrawPie(pen,301,128,170,138,20,270);
                g.DrawLine(pen,55,338,435,290);
                g.DrawString("Набор прямоугольников и сектор\nЛиния с составным штрихом",labelFont,text,55,385); break;
            default:
                pen.EndCap=LineCap.ArrowAnchor;
                g.FillEllipse(gradient,45,140,180,105); g.DrawEllipse(pen,45,140,180,105);
                g.DrawLines(pen,points);
                g.DrawBeziers(pen,new[]{new Point(55,340),new Point(90,290),new Point(155,286),new Point(240,328),new Point(300,370),new Point(380,320),new Point(430,295)});
                g.DrawString("Эллипс, ломаная и кривые Безье",labelFont,text,55,385); break;
        }
        g.DrawString("Щёлкните на форме, чтобы поставить значок компаса.",Font,text,40,102);
        if(mark is Point p)
        {
            using var path=new GraphicsPath(FillMode.Alternate);
            path.AddPolygon(new[]{new Point(p.X,p.Y-29),new Point(p.X+8,p.Y-8),new Point(p.X+29,p.Y),new Point(p.X+8,p.Y+8),
                new Point(p.X,p.Y+29),new Point(p.X-8,p.Y+8),new Point(p.X-29,p.Y),new Point(p.X-8,p.Y-8)});
            path.AddEllipse(p.X-4,p.Y-4,8,8);
            g.FillPath(text,path);
        }
    }

    private static Button MakeButton(string text,Action action)
    {
        var b=new Button{Text=text,AutoSize=true}; b.Click+=(_,__)=>action(); return b;
    }
    private static ComboBox CreateCombo(params string[] items)
    {
        var box=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
        box.Items.AddRange(items); box.SelectedIndex=0; return box;
    }
    private void BuildModePicker()
    {
        int current=(int)picture.SizeMode;
        foreach(var old in modeSlot.Controls.Cast<Control>().ToArray()) old.Dispose();
        if(picker.SelectedIndex==0)
        {
            var list=new ListBox{Width=175,Height=82};
            list.Items.AddRange(modes); list.SelectedIndex=current;
            list.SelectedIndexChanged+=(_,__)=>picture.SizeMode=(PictureBoxSizeMode)list.SelectedIndex;
            modeSlot.Controls.Add(list);
        }
        else if(picker.SelectedIndex==1)
        {
            var box=CreateCombo(modes); box.SelectedIndex=current;
            box.SelectedIndexChanged+=(_,__)=>picture.SizeMode=(PictureBoxSizeMode)box.SelectedIndex;
            modeSlot.Controls.Add(box);
        }
        else
        {
            Control host=picker.SelectedIndex==2 ? new GroupBox{Text="Режим"} : new Panel();
            host.Size=new Size(175,116);
            for(int i=0;i<modes.Length;i++)
            {
                var mode=(PictureBoxSizeMode)i;
                var button=new RadioButton{Text=modes[i],AutoSize=true,Location=new Point(8,15+i*19),Checked=i==current};
                button.CheckedChanged+=(_,__)=>{ if(button.Checked) picture.SizeMode=mode; };
                host.Controls.Add(button);
            }
            modeSlot.Controls.Add(host);
        }
    }
    private void ChooseColor()
    {
        using var dialog=new ColorDialog{Color=ink};
        if(dialog.ShowDialog(this)==DialogResult.OK){ ink=dialog.Color; Invalidate(); }
    }
    private void ChooseFont()
    {
        using var dialog=new FontDialog{Font=outputFont??Font};
        if(dialog.ShowDialog(this)==DialogResult.OK)
        {
            outputFont?.Dispose(); outputFont=(Font)dialog.Font.Clone(); Invalidate();
        }
    }
    private void OpenImage()
    {
        using var dialog=new OpenFileDialog{Filter="Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Все файлы|*.*"};
        if(dialog.ShowDialog(this)!=DialogResult.OK) return;
        try
        {
            using var source=Image.FromFile(dialog.FileName);
            var copy=new Bitmap(source); var old=image; image=copy;
            RefreshBitmap(); old?.Dispose();
        }
        catch(Exception error) when(error is ArgumentException || error is System.IO.IOException || error is System.Runtime.InteropServices.ExternalException)
        {
            MessageBox.Show(this,error.Message,"Ошибка загрузки");
        }
    }
    internal static Bitmap ToGrayscale(Image input)
    {
        var copy=new Bitmap(input);
        for(int y=0;y<copy.Height;y++)
            for(int x=0;x<copy.Width;x++)
            {
                var pixel=copy.GetPixel(x,y);
                int grey=(pixel.R*299+pixel.G*587+pixel.B*114+500)/1000;
                copy.SetPixel(x,y,Color.FromArgb(pixel.A,grey,grey,grey));
            }
        return copy;
    }
    private void RefreshBitmap()
    {
        picture.Image=null; modified?.Dispose();
        modified=image!=null && grayscale.Checked ? ToGrayscale(image) : null;
        picture.Image=(Image?)modified??image;
        preview.Invalidate();
    }
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        picture.Image=null; image?.Dispose(); modified?.Dispose(); outputFont?.Dispose(); resource.Image?.Dispose();
    }
    private sealed class PreviewPanel : Panel
    {
        public PreviewPanel(){ DoubleBuffered=true; }
    }
}
