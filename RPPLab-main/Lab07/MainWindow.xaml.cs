using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab07;

public partial class MainWindow : Window
{
    private Shape _left=null!;
    private Shape _right=null!;
    private bool _configuring;

    public MainWindow()
    {
        InitializeComponent();
        FigureMode.SelectedIndex=PanelMode.SelectedIndex=GeometryMode.SelectedIndex=TransformMode.SelectedIndex=0;
        FigureMode.SelectionChanged+=(_,_)=>Draw();
        PanelMode.SelectionChanged+=(_,_)=>Draw();
        GeometryMode.SelectionChanged+=(_,_)=>Draw();
        TransformMode.SelectionChanged+=(_,_)=>ConfigureTransforms();
        First.ValueChanged+=(_,_)=>ApplyTransforms();
        Second.ValueChanged+=(_,_)=>ApplyTransforms();
        Reset.Click+=(_,_)=>ConfigureTransforms();
        Draw();
        ConfigureTransforms();
    }

    private Shape MakeShape(string kind,Brush brush)
    {
        Shape shape=kind switch
        {
            "Rectangle"=>new Rectangle{RadiusX=8,RadiusY=8,Fill=brush},
            "Ellipse"=>new Ellipse{Fill=brush},
            "Polygon"=>new Polygon{Points=Points(5,112,40,12,103,25,153,100,83,125),Fill=brush,Stretch=Stretch.Fill},
            "Polyline"=>new Polyline{Points=Points(4,100,36,36,80,78,125,20,155,65),Stretch=Stretch.Fill},
            _=>new Line{X1=8,Y1=112,X2=150,Y2=12,Stretch=Stretch.Fill}
        };
        shape.Width=156; shape.Height=124; shape.StrokeThickness=4;
        shape.Stroke=shape.Fill==null ? brush : Brushes.SlateGray;
        shape.StrokeLineJoin=PenLineJoin.Round;
        shape.StrokeDashArray=new DoubleCollection{3,2};
        shape.StrokeStartLineCap=PenLineCap.Round;
        shape.StrokeEndLineCap=PenLineCap.Triangle;
        shape.RenderTransformOrigin=new Point(.5,.5);
        return shape;
    }
    private static PointCollection Points(params double[] coordinates)
    {
        var points=new PointCollection();
        for(int i=0;i<coordinates.Length;i+=2) points.Add(new Point(coordinates[i],coordinates[i+1]));
        return points;
    }
    private Path MakeBadge()
    {
        Geometry circle=(Geometry)FindResource("BadgeCircle");
        Geometry diamond=Geometry.Parse("M 42,2 L 82,42 42,82 2,42 Z");
        Geometry geometry;
        if(GeometryMode.SelectedIndex==0)
        {
            var group=new GeometryGroup{FillRule=FillRule.EvenOdd}; group.Children.Add(circle); group.Children.Add(diamond); geometry=group;
        }
        else geometry=new CombinedGeometry(GeometryCombineMode.Exclude,circle,diamond);
        return new Path{Data=geometry,Fill=(Brush)FindResource("ColdBrush"),Stroke=Brushes.SlateGray,
            StrokeThickness=2,Width=82,Height=82,Stretch=Stretch.Uniform,Margin=new Thickness(8)};
    }
    private void Draw()
    {
        string[][] pairs={new[]{"Rectangle","Polygon"},new[]{"Ellipse","Polyline"},new[]{"Polyline","Rectangle"},
            new[]{"Ellipse","Polygon"},new[]{"Ellipse","Line"}};
        string[] pair=pairs[FigureMode.SelectedIndex];
        _left=MakeShape(pair[0],(Brush)FindResource("ColdBrush"));
        _right=MakeShape(pair[1],(Brush)FindResource("WarmBrush"));
        var left=new Grid();
        var right=new Grid();
        var leftShape=new Grid{Margin=new Thickness(0,30,0,95)};
        leftShape.Children.Add(_left); left.Children.Add(leftShape);
        left.Children.Add(new TextBlock{Text="Grid · "+pair[0],Margin=new Thickness(8),VerticalAlignment=VerticalAlignment.Top});
        var badge=MakeBadge(); badge.HorizontalAlignment=HorizontalAlignment.Center; badge.VerticalAlignment=VerticalAlignment.Bottom; left.Children.Add(badge);
        var drawing=new Canvas{Width=265,Height=215};
        Canvas.SetLeft(_right,54); Canvas.SetTop(_right,45);
        drawing.Children.Add(_right);
        right.Children.Add(PanelMode.SelectedIndex==0
            ? drawing
            : new Viewbox{Child=new Grid{Width=265,Height=215,Children={drawing}},Stretch=Stretch.Uniform,Margin=new Thickness(18,35,18,30)});
        if(PanelMode.SelectedIndex==0)
        {
            drawing.HorizontalAlignment=HorizontalAlignment.Center;
            drawing.VerticalAlignment=VerticalAlignment.Center;
        }
        right.Children.Add(new TextBlock{Text=(PanelMode.SelectedIndex==0 ? "Canvas · " : "Viewbox · ")+pair[1],
            Margin=new Thickness(8),VerticalAlignment=VerticalAlignment.Top});
        LeftScene.Content=left; Right.Content=right;
        ApplyTransforms();
    }

    private void ConfigureTransforms()
    {
        _configuring=true;
        bool translate=TransformMode.SelectedIndex<2;
        bool rotate=TransformMode.SelectedIndex%2==0;
        FirstLabel.Text=translate?"Сдвиг по X":"Наклон по X";
        SecondLabel.Text=rotate?"Угол вращения":"Масштаб, %";
        First.Minimum=translate?-70:-35; First.Maximum=translate?70:35; First.Value=0;
        Second.Minimum=rotate?-180:50; Second.Maximum=rotate?180:160; Second.Value=rotate?0:100;
        _configuring=false;
        ApplyTransforms();
    }
    private void ApplyTransforms()
    {
        if(_configuring || _left==null || _right==null) return;
        _left.RenderTransform=TransformMode.SelectedIndex<2 ? new TranslateTransform(First.Value,0) : new SkewTransform(First.Value,0);
        _right.RenderTransform=TransformMode.SelectedIndex%2==0 ? new RotateTransform(Second.Value) : new ScaleTransform(Second.Value/100,Second.Value/100);
    }
}
