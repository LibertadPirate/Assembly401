using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x0200084E RID: 2126
public abstract class GClass953
{
	// Token: 0x060044B2 RID: 17586 RVA: 0x001A5618 File Offset: 0x001A3818
	public static string Transliterate(this string text, string locale)
	{
		if (!(locale == "ru"))
		{
			return GClass953.Dictionary_0.Aggregate(text, new Func<string, KeyValuePair<string, string>, string>(GClass953.Class602.class602_0.method_0));
		}
		return text;
	}

	// Token: 0x060044B3 RID: 17587 RVA: 0x001A5653 File Offset: 0x001A3853
	public static string Transliterate(this string text)
	{
		return text.Transliterate(LocaleManagerClass.LocaleManagerClass.String_0);
	}

	// Token: 0x060044B4 RID: 17588 RVA: 0x0037DFC8 File Offset: 0x0037C1C8
	static GClass953()
	{
		GClass953.Dictionary_0.Add("Є", "Ye");
		GClass953.Dictionary_0.Add("І", "I");
		GClass953.Dictionary_0.Add("Ѓ", "G");
		GClass953.Dictionary_0.Add("і", "i");
		GClass953.Dictionary_0.Add("№", "#");
		GClass953.Dictionary_0.Add("є", "ye");
		GClass953.Dictionary_0.Add("ѓ", "g");
		GClass953.Dictionary_0.Add("А", "A");
		GClass953.Dictionary_0.Add("Б", "B");
		GClass953.Dictionary_0.Add("В", "V");
		GClass953.Dictionary_0.Add("Г", "G");
		GClass953.Dictionary_0.Add("Д", "D");
		GClass953.Dictionary_0.Add("Е", "E");
		GClass953.Dictionary_0.Add("Ё", "Yo");
		GClass953.Dictionary_0.Add("Ж", "Zh");
		GClass953.Dictionary_0.Add("З", "Z");
		GClass953.Dictionary_0.Add("И", "I");
		GClass953.Dictionary_0.Add("Й", "Y");
		GClass953.Dictionary_0.Add("К", "K");
		GClass953.Dictionary_0.Add("Л", "L");
		GClass953.Dictionary_0.Add("М", "M");
		GClass953.Dictionary_0.Add("Н", "N");
		GClass953.Dictionary_0.Add("О", "O");
		GClass953.Dictionary_0.Add("П", "P");
		GClass953.Dictionary_0.Add("Р", "R");
		GClass953.Dictionary_0.Add("С", "S");
		GClass953.Dictionary_0.Add("Т", "T");
		GClass953.Dictionary_0.Add("У", "U");
		GClass953.Dictionary_0.Add("Ф", "F");
		GClass953.Dictionary_0.Add("Х", "H");
		GClass953.Dictionary_0.Add("Ц", "C");
		GClass953.Dictionary_0.Add("Ч", "Ch");
		GClass953.Dictionary_0.Add("Ш", "Sh");
		GClass953.Dictionary_0.Add("Щ", "Sch");
		GClass953.Dictionary_0.Add("Ъ", "'");
		GClass953.Dictionary_0.Add("Ы", "Y");
		GClass953.Dictionary_0.Add("Ь", "");
		GClass953.Dictionary_0.Add("Э", "E");
		GClass953.Dictionary_0.Add("Ю", "Yu");
		GClass953.Dictionary_0.Add("Я", "Ya");
		GClass953.Dictionary_0.Add("а", "a");
		GClass953.Dictionary_0.Add("б", "b");
		GClass953.Dictionary_0.Add("в", "v");
		GClass953.Dictionary_0.Add("г", "g");
		GClass953.Dictionary_0.Add("д", "d");
		GClass953.Dictionary_0.Add("е", "e");
		GClass953.Dictionary_0.Add("ё", "yo");
		GClass953.Dictionary_0.Add("ж", "zh");
		GClass953.Dictionary_0.Add("з", "z");
		GClass953.Dictionary_0.Add("и", "i");
		GClass953.Dictionary_0.Add("й", "y");
		GClass953.Dictionary_0.Add("к", "k");
		GClass953.Dictionary_0.Add("л", "l");
		GClass953.Dictionary_0.Add("м", "m");
		GClass953.Dictionary_0.Add("н", "n");
		GClass953.Dictionary_0.Add("о", "o");
		GClass953.Dictionary_0.Add("п", "p");
		GClass953.Dictionary_0.Add("р", "r");
		GClass953.Dictionary_0.Add("с", "s");
		GClass953.Dictionary_0.Add("т", "t");
		GClass953.Dictionary_0.Add("у", "u");
		GClass953.Dictionary_0.Add("ф", "f");
		GClass953.Dictionary_0.Add("х", "h");
		GClass953.Dictionary_0.Add("ц", "c");
		GClass953.Dictionary_0.Add("ч", "ch");
		GClass953.Dictionary_0.Add("ш", "sh");
		GClass953.Dictionary_0.Add("щ", "sch");
		GClass953.Dictionary_0.Add("ъ", "");
		GClass953.Dictionary_0.Add("ы", "y");
		GClass953.Dictionary_0.Add("ь", "");
		GClass953.Dictionary_0.Add("э", "e");
		GClass953.Dictionary_0.Add("ю", "yu");
		GClass953.Dictionary_0.Add("я", "ya");
		GClass953.Dictionary_0.Add("«", "");
		GClass953.Dictionary_0.Add("»", "");
		GClass953.Dictionary_0.Add("—", "-");
	}

	// Token: 0x04003854 RID: 14420
	[NonSerialized]
	public static Dictionary<string, string> Dictionary_0 = new Dictionary<string, string>();

	// Token: 0x02002529 RID: 9513
	[CompilerGenerated]
	[Serializable]
	public class Class602
	{
		// Token: 0x06011670 RID: 71280 RVA: 0x00234D65 File Offset: 0x00232F65
		public string method_0(string current, KeyValuePair<string, string> key)
		{
			return current.Replace(key.Key, key.Value);
		}

		// Token: 0x0400DB1A RID: 56090
		public static readonly GClass953.Class602 class602_0 = new GClass953.Class602();

		// Token: 0x0400DB1B RID: 56091
		public static Func<string, KeyValuePair<string, string>, string> func_0;
	}
}
