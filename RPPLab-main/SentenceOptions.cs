using System;
using System.Linq;

internal static class SentenceOptions
{
    public static readonly string[] Subjects = ("Математика|Физика|История|География|Астрономия|Биология|Информатика|Литература|Политология|Рисование|Пение|Черчение|Физкультура|Ботаника|Социология|Химия|Философия|Геология|Экология|Психология|Антропология|Культурология|Геометрия|Лингвистика|Информатика").Split('|');
    public static readonly string[][] Layouts =
    {
        new[]{"подлежащее","глагол","дополнение"}, new[]{"предлог","определение","место"},
        new[]{"прилагательное","подлежащее","наречие"}, new[]{"прилагательное","подлежащее","глагол"},
        new[]{"подлежащее","союз","подлежащее"}, new[]{"подлежащее","предлог","место"},
        new[]{"предлог","место","наречие"}, new[]{"глагол","наречие","дополнение"}
    };
    public static readonly string[] Orders = {"CLR","CLR","LCR","RCL","RLC","CRL","LRC","LRC"};
    public static readonly string[] Romans = {"I","II","III","IV","V","VI","VII","VIII"};
    public static string[] Words(string role, string subject)
    {
        switch (role)
        {
            case "подлежащее": return new[]{"студент","преподаватель","исследователь"};
            case "дополнение": return new[]{"тему «"+subject+"»","теорию","материал"};
            case "глагол": return new[]{"изучает","объясняет","повторяет"};
            case "предлог": return new[]{"в","при","около"};
            case "определение": return new[]{"учебном","главном","новом"};
            case "прилагательное": return new[]{"внимательный","опытный","любознательный"};
            case "место": return new[]{"кабинете","центре","классе"};
            case "союз": return new[]{"и","или","либо"};
            default: return new[]{"внимательно","подробно","самостоятельно"};
        }
    }
    public static string Build(int variant, string topic, string[] w, bool exclaim)
    {
        if (w.Any(string.IsNullOrWhiteSpace)) return "Выберите слова во всех трёх списках.";
        string sentence;
        switch(variant)
        {
            case 0: sentence = string.Join(" ", w); break;
            case 1:
                string adj = w[0]=="около" ? w[1].Replace("ом","ого") : w[1];
                string place = w[0]=="около" && w[2].EndsWith("е") ? w[2].Substring(0,w[2].Length-1)+"а" : w[2];
                sentence = w[0]+" "+adj+" "+place+" обсуждают тему «"+topic+"»"; break;
            case 2: sentence = w[0]+" "+w[1]+" "+w[2]+" изучает тему «"+topic+"»"; break;
            case 3: sentence = string.Join(" ",w)+" тему «"+topic+"»"; break;
            case 4: sentence = string.Join(" ",w)+(w[1]=="и" ? " изучают" : " изучает")+" тему «"+topic+"»"; break;
            case 5: sentence = w[0]+" изучает тему «"+topic+"» "+Location(w[1],w[2]); break;
            case 6: sentence = Location(w[0],w[1])+" студент "+w[2]+" изучает тему «"+topic+"»"; break;
            default: sentence = "студент "+w[1]+" "+w[0]+" "+w[2]; break;
        }
        return char.ToUpper(sentence[0])+sentence.Substring(1)+(exclaim ? "!" : ".");
    }
    private static string Location(string preposition,string place)
    {
        return preposition+" "+(preposition=="около" && place.EndsWith("е") ? place.Substring(0,place.Length-1)+"а" : place);
    }
}
