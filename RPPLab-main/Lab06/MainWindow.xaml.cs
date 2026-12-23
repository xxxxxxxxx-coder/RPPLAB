using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Lab06;

public partial class MainWindow : Window
{
    private readonly DockPanel _dock=new();
    private readonly string[] _initialWords;
    private bool _resetting;

    public MainWindow()
    {
        InitializeComponent();
        _initialWords=List.Items.Cast<ListBoxItem>().Select(item=>item.Content.ToString()!).ToArray();
        Topic.ItemsSource=SentenceOptions.Subjects.Select((s,i)=>$"{i+1}. {s}");
        Order.ItemsSource=SentenceOptions.Romans;
        foreach(var selector in new[]{Topic,Order,LayoutMode,DisplayMode,EditMode,ValidationMode}) selector.SelectedIndex=0;
        Topic.SelectionChanged+=(_,_)=>ResetWords();
        Order.SelectionChanged+=(_,_)=>ResetWords();
        LayoutMode.SelectionChanged+=(_,_)=>ChangeLayout();
        DisplayMode.SelectionChanged+=(_,_)=>ShowPhrase();
        EditMode.SelectionChanged+=(_,_)=>CopySelection();
        List.SelectionChanged+=(_,_)=>{ if(EditMode.SelectedIndex==0) CopySelection(); ShowPhrase(); };
        Combo.SelectionChanged+=(_,_)=>{ if(EditMode.SelectedIndex==1) CopySelection(); ShowPhrase(); };
        Editor.PreviewTextInput+=(_,e)=>{
            if(ValidationMode.SelectedIndex==0 && !Valid(e.Text)) { e.Handled=true; Status.Text="Введите слово буквами."; }
        };
        Editor.PreviewKeyDown+=(_,e)=>{
            if(ValidationMode.SelectedIndex==1 && IsDigit(e.Key) && (Keyboard.Modifiers & ModifierKeys.Control)==0)
            { e.Handled=true; Status.Text="Цифры в словах запрещены."; }
        };
        DataObject.AddPastingHandler(Editor,(_,e)=>{
            if(e.DataObject.GetData(DataFormats.UnicodeText) is not string value || !Valid(value)) e.CancelCommand();
        });
        Add.Click+=(_,_)=>ChangeWord(0);
        Edit.Click+=(_,_)=>ChangeWord(1);
        Remove.Click+=(_,_)=>ChangeWord(2);
        ResetWords();
    }

    private static bool Valid(string value)=>value.All(ch=>char.IsLetter(ch) || ch==' ' || ch=='-' || ch=='«' || ch=='»');
    private static bool IsDigit(Key key)=>(key>=Key.D0 && key<=Key.D9)||(key>=Key.NumPad0 && key<=Key.NumPad9);
    private Selector Target=>EditMode.SelectedIndex==0 ? List : Combo;
    private void CopySelection()
    {
        if(!_resetting && Target.SelectedItem is string text) Editor.Text=text;
    }
    private void ChangeLayout()
    {
        if(LayoutMode.SelectedIndex==1)
        {
            ContentGrid.Children.Remove(ContentBody);
            _dock.Children.Add(ContentBody); Host.Content=_dock;
        }
        else
        {
            _dock.Children.Remove(ContentBody);
            ContentGrid.Children.Add(ContentBody); Host.Content=ContentGrid;
        }
    }
    private void ResetWords()
    {
        _resetting=true;
        string topic=SentenceOptions.Subjects[Topic.SelectedIndex];
        string order=SentenceOptions.Orders[Order.SelectedIndex];
        string[] names=SentenceOptions.Layouts[Order.SelectedIndex];
        Words.Children.Clear(); List.Items.Clear(); Combo.Items.Clear(); Radios.Children.Clear();
        for(int i=0;i<order.Length;i++)
        {
            string role=names[i];
            string[] values=role=="глагол" && order[i]=='L' ? _initialWords : SentenceOptions.Words(role,topic);
            Control control;
            if(order[i]=='C')
            {
                foreach(string item in values) Combo.Items.Add(item);
                Combo.SelectedIndex=0; control=Combo;
            }
            else if(order[i]=='L')
            {
                foreach(string item in values) List.Items.Add(item);
                List.SelectedIndex=0; control=List;
            }
            else
            {
                foreach(string item in values)
                {
                    var radio=new RadioButton{Content=item,Margin=new Thickness(4)};
                    radio.Checked+=(_,_)=>ShowPhrase(); Radios.Children.Add(radio);
                }
                ((RadioButton)Radios.Children[0]).IsChecked=true; control=Group;
            }
            if(control.Parent is Panel old) old.Children.Remove(control);
            var section=new StackPanel{Margin=new Thickness(0,0,12,0)};
            section.Children.Add(new TextBlock{Text=role});
            section.Children.Add(control); Words.Children.Add(section);
        }
        _resetting=false; CopySelection(); ShowPhrase();
    }
    private void ChangeWord(int operation)
    {
        var target=Target;
        int index=target.SelectedIndex;
        string text=Editor.Text.Trim();
        if(operation!=2 && (text.Length==0 || !Valid(text))) { Status.Text="Введите слово буквами."; return; }
        if(operation!=0 && index<0) { Status.Text="Выберите слово в списке."; return; }
        Status.Text="";
        if(operation==0) target.SelectedIndex=target.Items.Add(text);
        if(operation==1)
        {
            target.Items[index]=text; target.SelectedIndex=index;
        }
        if(operation==2)
        {
            target.Items.RemoveAt(index); target.SelectedIndex=System.Math.Min(index,target.Items.Count-1);
            if(target.Items.Count==0) Editor.Clear();
        }
        ShowPhrase();
    }
    private void ShowPhrase()
    {
        if(_resetting) return;
        string selected=Radios.Children.OfType<RadioButton>().FirstOrDefault(r=>r.IsChecked==true)?.Content?.ToString()??"";
        var values=SentenceOptions.Orders[Order.SelectedIndex].Select(ch=>ch=='C'?Combo.SelectedItem as string??"":ch=='L'?List.SelectedItem as string??"":selected).ToArray();
        var phrase=SentenceOptions.Build(Order.SelectedIndex,SentenceOptions.Subjects[Topic.SelectedIndex],values,false);
        bool expanded=Result.Content is not Expander existing || existing.IsExpanded;
        FrameworkElement message=DisplayMode.SelectedIndex<2
            ? new Label{Content=new TextBlock{Text=phrase,TextWrapping=TextWrapping.Wrap},FontSize=19}
            : new TextBlock{Text=phrase,TextWrapping=TextWrapping.Wrap,FontSize=19};
        if(DisplayMode.SelectedIndex%2==0)
            Result.Content=new ScrollViewer{Content=message,MaxHeight=115,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
        else Result.Content=new Expander{Header="Построенное предложение",IsExpanded=expanded,Content=message};
    }
}
