using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Lab04;

public class Form1 : Form
{
    private readonly ComboBox topic = Select(SentenceOptions.Subjects.Select((s,i)=>$"{i+1}. {s}").ToArray());
    private readonly ComboBox layout = Select(SentenceOptions.Romans);
    private readonly ComboBox fill = Select(new[]{"А: Add","Б: AddRange"});
    private readonly ComboBox insert = Select(new[]{"I: в конец","II: в начало"});
    private readonly ComboBox shortcut = Select(new[]{"Alt+E","Ctrl+F4","Alt+Shift+I","Shift+U","Ctrl+S","Ctrl+Shift+F6","Ctrl+Alt+K","Alt+F9"});
    private readonly ComboBox combo = new ComboBox { Width=205, DropDownWidth=260 };
    private readonly ListBox list = new ListBox { Width=205, Height=105 };
    private readonly FlowLayoutPanel radios = new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.TopDown, WrapContents=false, AutoScroll=true };
    private readonly TextBox word = new TextBox { Width=205 };
    private readonly TextBox radioWord = new TextBox { Width=205 };
    private readonly Label result = new Label { AutoSize=true, MaximumSize=new Size(850,0), Font=new Font("Segoe UI",13) };
    private readonly Label status = new Label { AutoSize=true };
    private readonly CheckBox foreachMode = new CheckBox { Text="Обход RadioButton через foreach (часть III)", Checked=true, AutoSize=true };
    private readonly CheckBox exclaim = new CheckBox { Text="Восклицательное предложение", AutoSize=true };
    private readonly FlowLayoutPanel columns = Row();
    private int comboIndex=-1;
    private bool updating;

    public Form1()
    {
        Text="ЛР № 4. Построитель предложений";
        ClientSize=new Size(940,490); MinimumSize=new Size(780,425);
        Font=new Font("Segoe UI",10);
        var root=Row();
        root.Dock=DockStyle.Fill; root.FlowDirection=FlowDirection.TopDown; root.WrapContents=false;
        root.Padding=new Padding(14); root.AutoScroll=true;
        root.Controls.Add(Row(Labeled("Тема",topic), Labeled("Порядок слов",layout), Labeled("Заполнение ComboBox",fill)));
        root.Controls.Add(Row(Labeled("Новый RadioButton",insert), Labeled("Добавить в ComboBox",shortcut)));
        root.Controls.Add(columns);
        root.Controls.Add(Row(exclaim,foreachMode));
        root.Controls.Add(result);
        root.Controls.Add(new Label { Text="ComboBox: выбранная комбинация добавляет, F2 заменяет, Ctrl+Delete удаляет.", AutoSize=true });
        root.Controls.Add(status);
        Controls.Add(root);
        combo.AutoCompleteMode=AutoCompleteMode.SuggestAppend;
        combo.AutoCompleteSource=AutoCompleteSource.ListItems;
        combo.DropDown += (_,__)=> status.Text=$"Слов в ComboBox: {combo.Items.Count}";
        combo.SelectionChangeCommitted+=(_,__)=>comboIndex=combo.SelectedIndex;
        combo.SelectedIndexChanged+=(_,__)=>{ if(combo.SelectedIndex>=0) comboIndex=combo.SelectedIndex; UpdatePhrase(); };
        combo.TextChanged+=(_,__)=>UpdatePhrase();
        list.SelectedIndexChanged+=(_,__)=>{ if(list.SelectedItem is string s) word.Text=s; UpdatePhrase(); };
        exclaim.CheckedChanged+=(_,__)=>UpdatePhrase();
        foreachMode.CheckedChanged+=(_,__)=>UpdatePhrase();
        foreach(var control in new[]{topic,layout,fill}) control.SelectedIndexChanged+=(_,__)=>ResetWords();
        ResetWords();
    }

    private static ComboBox Select(string[] values)
    {
        var box=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=205};
        box.Items.AddRange(values); box.SelectedIndex=0; return box;
    }
    private static FlowLayoutPanel Row(params Control[] controls)
    {
        var row=new FlowLayoutPanel { AutoSize=true, Margin=new Padding(0,2,0,2) };
        row.Controls.AddRange(controls); return row;
    }
    private static FlowLayoutPanel Labeled(string name, params Control[] controls)
    {
        var panel=Row(new Label{Text=name,AutoSize=true});
        panel.FlowDirection=FlowDirection.TopDown; panel.WrapContents=false;
        panel.Controls.AddRange(controls); return panel;
    }
    private static Button Button(string name, Action click)
    {
        var button=new Button { Text=name,AutoSize=true };
        button.Click+=(_,__)=>click(); return button;
    }

    private void ResetWords()
    {
        updating=true;
        var order=SentenceOptions.Orders[layout.SelectedIndex];
        var names=SentenceOptions.Layouts[layout.SelectedIndex];
        var subject=SentenceOptions.Subjects[topic.SelectedIndex];
        combo.Parent?.Controls.Remove(combo);
        list.Parent?.Controls.Remove(list);
        radios.Parent?.Controls.Remove(radios);
        word.Parent?.Controls.Remove(word);
        radioWord.Parent?.Controls.Remove(radioWord);
        foreach(var old in columns.Controls.Cast<Control>().ToArray()) old.Dispose();
        combo.Items.Clear(); list.Items.Clear();
        foreach(var old in radios.Controls.Cast<Control>().ToArray()) old.Dispose();
        comboIndex=-1;
        for(int i=0;i<order.Length;i++)
        {
            var values=SentenceOptions.Words(names[i],subject);
            switch(order[i])
            {
                case 'C':
                    if(fill.SelectedIndex==0)
                    {
                        combo.BeginUpdate();
                        try { foreach(var value in values) combo.Items.Add(value); }
                        finally { combo.EndUpdate(); }
                    }
                    else combo.Items.AddRange(values);
                    combo.SelectedIndex=0;
                    columns.Controls.Add(Labeled(names[i],combo)); break;
                case 'L':
                    list.Items.AddRange(values); list.SelectedIndex=0;
                    columns.Controls.Add(Labeled(names[i],list,word,
                        Row(Button("+",()=>EditList(0)),Button("Изменить",()=>EditList(1)),Button("Удалить",()=>EditList(2))))); break;
                default:
                    var group=new GroupBox{Text=names[i],Width=218,Height=120};
                    group.Controls.Add(radios);
                    foreach(var value in values) AddRadio(value,false);
                    ((RadioButton)radios.Controls[0]).Checked=true;
                    columns.Controls.Add(Labeled("Переключатели",group,radioWord,Button("Добавить слово",()=>AddRadio(radioWord.Text.Trim(),insert.SelectedIndex==1)))); break;
            }
        }
        updating=false; UpdatePhrase();
    }
    private void AddRadio(string value,bool atStart)
    {
        if(value.Length==0) return;
        var button=new RadioButton{Text=value,AutoSize=true};
        button.CheckedChanged+=(_,__)=>UpdatePhrase();
        radios.Controls.Add(button);
        if(atStart) radios.Controls.SetChildIndex(button,0);
        if(!updating){ button.Checked=true; radioWord.Clear(); }
    }
    private void EditList(int operation)
    {
        int i=list.SelectedIndex;
        string value=word.Text.Trim();
        if(operation==0 && value.Length>0) list.SelectedIndex=list.Items.Add(value);
        if(operation==1 && i>=0 && value.Length>0) list.Items[i]=value;
        if(operation==2 && i>=0)
        {
            list.Items.RemoveAt(i); list.SelectedIndex=Math.Min(i,list.Items.Count-1);
        }
        UpdatePhrase();
    }
    private void UpdatePhrase()
    {
        if(updating) return;
        string selected="";
        if(foreachMode.Checked)
        {
            foreach(RadioButton button in radios.Controls)
                if(button.Checked){ selected=button.Text; break; }
        }
        else if(layout.SelectedIndex%2==0)
        {
            for(int i=0;i<radios.Controls.Count;i++)
                if(radios.Controls[i] is RadioButton button && button.Checked){ selected=button.Text; break; }
        }
        else
        {
            int i=0;
            while(i<radios.Controls.Count)
            {
                if(radios.Controls[i] is RadioButton button && button.Checked){ selected=button.Text; break; }
                i++;
            }
        }
        string[] values=SentenceOptions.Orders[layout.SelectedIndex].Select(ch=>ch=='C' ? combo.Text : ch=='L' ? list.SelectedItem?.ToString() ?? "" : selected).ToArray();
        result.Text=SentenceOptions.Build(layout.SelectedIndex,SentenceOptions.Subjects[topic.SelectedIndex],values,exclaim.Checked);
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys keys)
    {
        Keys[] options={Keys.Alt|Keys.E,Keys.Control|Keys.F4,Keys.Alt|Keys.Shift|Keys.I,Keys.Shift|Keys.U,Keys.Control|Keys.S,Keys.Control|Keys.Shift|Keys.F6,Keys.Control|Keys.Alt|Keys.K,Keys.Alt|Keys.F9};
        if(combo.ContainsFocus && (keys==options[shortcut.SelectedIndex] || keys==Keys.F2 || keys==(Keys.Control|Keys.Delete)))
        {
            var value=combo.Text.Trim();
            if(keys==(Keys.Control|Keys.Delete))
            {
                if(comboIndex>=0 && comboIndex<combo.Items.Count)
                {
                    int current=comboIndex;
                    combo.Items.RemoveAt(current); comboIndex=-1;
                    combo.SelectedIndex=Math.Min(current,combo.Items.Count-1);
                    if(combo.Items.Count==0) combo.Text="";
                }
            }
            else if(value.Length>0 && keys==Keys.F2)
            {
                if(comboIndex>=0 && comboIndex<combo.Items.Count){ combo.Items[comboIndex]=value; combo.SelectedIndex=comboIndex; }
            }
            else if(value.Length>0) combo.SelectedIndex=combo.Items.Add(value);
            UpdatePhrase(); return true;
        }
        return base.ProcessCmdKey(ref msg,keys);
    }
}
