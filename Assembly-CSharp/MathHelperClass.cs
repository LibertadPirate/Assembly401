using System;
using System.Text.RegularExpressions;

// Token: 0x02000978 RID: 2424
public class MathHelperClass
{
	// Token: 0x17000B8D RID: 2957
	// (get) Token: 0x06004EE4 RID: 20196 RVA: 0x001AC81A File Offset: 0x001AAA1A
	// (set) Token: 0x06004EE5 RID: 20197 RVA: 0x001AC822 File Offset: 0x001AAA22
	public double Re
	{
		get
		{
			return this.Double_0;
		}
		set
		{
			this.Double_0 = value;
		}
	}

	// Token: 0x17000B8E RID: 2958
	// (get) Token: 0x06004EE6 RID: 20198 RVA: 0x001AC82B File Offset: 0x001AAA2B
	// (set) Token: 0x06004EE7 RID: 20199 RVA: 0x001AC833 File Offset: 0x001AAA33
	public double Im
	{
		get
		{
			return this.Double_1;
		}
		set
		{
			this.Double_1 = value;
		}
	}

	// Token: 0x17000B8F RID: 2959
	// (get) Token: 0x06004EE8 RID: 20200 RVA: 0x001AC83C File Offset: 0x001AAA3C
	public static MathHelperClass I
	{
		get
		{
			return new MathHelperClass(0.0, 1.0);
		}
	}

	// Token: 0x17000B90 RID: 2960
	// (get) Token: 0x06004EE9 RID: 20201 RVA: 0x001AC855 File Offset: 0x001AAA55
	public static MathHelperClass Zero
	{
		get
		{
			return new MathHelperClass(0.0, 0.0);
		}
	}

	// Token: 0x17000B91 RID: 2961
	// (get) Token: 0x06004EEA RID: 20202 RVA: 0x001AC86E File Offset: 0x001AAA6E
	public static MathHelperClass One
	{
		get
		{
			return new MathHelperClass(1.0, 0.0);
		}
	}

	// Token: 0x06004EEB RID: 20203 RVA: 0x001AC887 File Offset: 0x001AAA87
	public MathHelperClass()
	{
		this.Re = 0.0;
		this.Im = 0.0;
	}

	// Token: 0x06004EEC RID: 20204 RVA: 0x001AC8AD File Offset: 0x001AAAAD
	public MathHelperClass(double real_part)
	{
		this.Re = real_part;
		this.Im = 0.0;
	}

	// Token: 0x06004EED RID: 20205 RVA: 0x001AC8CB File Offset: 0x001AAACB
	public MathHelperClass(double real_part, double imaginary_part)
	{
		this.Re = real_part;
		this.Im = imaginary_part;
	}

	// Token: 0x06004EEE RID: 20206 RVA: 0x001AC8E1 File Offset: 0x001AAAE1
	public MathHelperClass(string s)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004EEF RID: 20207 RVA: 0x003C0DD8 File Offset: 0x003BEFD8
	public static Match Test(string s)
	{
		string text = "([0-9]+[.]?[0-9]*|[.][0-9]+)";
		string text2 = "[-]?" + text;
		return new Regex(string.Concat(new string[]
		{
			"^(?<RePart>(",
			text2,
			")[-+](?<ImPart>(",
			text,
			"))[i])$"
		})).Match(s);
	}

	// Token: 0x06004EF0 RID: 20208 RVA: 0x001AC8EE File Offset: 0x001AAAEE
	public static MathHelperClass operator +(MathHelperClass a, MathHelperClass b)
	{
		return new MathHelperClass(a.Re + b.Re, a.Im + b.Im);
	}

	// Token: 0x06004EF1 RID: 20209 RVA: 0x001AC90F File Offset: 0x001AAB0F
	public static MathHelperClass operator +(MathHelperClass a, double b)
	{
		return new MathHelperClass(a.Re + b, a.Im);
	}

	// Token: 0x06004EF2 RID: 20210 RVA: 0x001AC924 File Offset: 0x001AAB24
	public static MathHelperClass operator +(double a, MathHelperClass b)
	{
		return new MathHelperClass(a + b.Re, b.Im);
	}

	// Token: 0x06004EF3 RID: 20211 RVA: 0x001AC939 File Offset: 0x001AAB39
	public static MathHelperClass operator -(MathHelperClass a, MathHelperClass b)
	{
		return new MathHelperClass(a.Re - b.Re, a.Im - b.Im);
	}

	// Token: 0x06004EF4 RID: 20212 RVA: 0x001AC95A File Offset: 0x001AAB5A
	public static MathHelperClass operator -(MathHelperClass a, double b)
	{
		return new MathHelperClass(a.Re - b, a.Im);
	}

	// Token: 0x06004EF5 RID: 20213 RVA: 0x001AC96F File Offset: 0x001AAB6F
	public static MathHelperClass operator -(double a, MathHelperClass b)
	{
		return new MathHelperClass(a - b.Re, -b.Im);
	}

	// Token: 0x06004EF6 RID: 20214 RVA: 0x001AC985 File Offset: 0x001AAB85
	public static MathHelperClass operator -(MathHelperClass a)
	{
		return new MathHelperClass(-a.Re, -a.Im);
	}

	// Token: 0x06004EF7 RID: 20215 RVA: 0x001AC99A File Offset: 0x001AAB9A
	public static MathHelperClass operator *(MathHelperClass a, MathHelperClass b)
	{
		return new MathHelperClass(a.Re * b.Re - a.Im * b.Im, a.Im * b.Re + a.Re * b.Im);
	}

	// Token: 0x06004EF8 RID: 20216 RVA: 0x001AC9D7 File Offset: 0x001AABD7
	public static MathHelperClass operator *(MathHelperClass a, double d)
	{
		return new MathHelperClass(d) * a;
	}

	// Token: 0x06004EF9 RID: 20217 RVA: 0x001AC9E5 File Offset: 0x001AABE5
	public static MathHelperClass operator *(double d, MathHelperClass a)
	{
		return new MathHelperClass(d) * a;
	}

	// Token: 0x06004EFA RID: 20218 RVA: 0x001AC9F3 File Offset: 0x001AABF3
	public static MathHelperClass operator /(MathHelperClass a, MathHelperClass b)
	{
		return a * MathHelperClass.Conj(b) * (1.0 / (MathHelperClass.Abs(b) * MathHelperClass.Abs(b)));
	}

	// Token: 0x06004EFB RID: 20219 RVA: 0x001ACA1D File Offset: 0x001AAC1D
	public static MathHelperClass operator /(MathHelperClass a, double b)
	{
		return a * (1.0 / b);
	}

	// Token: 0x06004EFC RID: 20220 RVA: 0x001ACA30 File Offset: 0x001AAC30
	public static MathHelperClass operator /(double a, MathHelperClass b)
	{
		return a * MathHelperClass.Conj(b) * (1.0 / (MathHelperClass.Abs(b) * MathHelperClass.Abs(b)));
	}

	// Token: 0x06004EFD RID: 20221 RVA: 0x001ACA5A File Offset: 0x001AAC5A
	public static bool operator ==(MathHelperClass a, MathHelperClass b)
	{
		return a.Re == b.Re && a.Im == b.Im;
	}

	// Token: 0x06004EFE RID: 20222 RVA: 0x001ACA7A File Offset: 0x001AAC7A
	public static bool operator ==(MathHelperClass a, double b)
	{
		return a == new MathHelperClass(b);
	}

	// Token: 0x06004EFF RID: 20223 RVA: 0x001ACA88 File Offset: 0x001AAC88
	public static bool operator ==(double a, MathHelperClass b)
	{
		return new MathHelperClass(a) == b;
	}

	// Token: 0x06004F00 RID: 20224 RVA: 0x001ACA96 File Offset: 0x001AAC96
	public static bool operator !=(MathHelperClass a, MathHelperClass b)
	{
		return !(a == b);
	}

	// Token: 0x06004F01 RID: 20225 RVA: 0x001ACAA2 File Offset: 0x001AACA2
	public static bool operator !=(MathHelperClass a, double b)
	{
		return !(a == b);
	}

	// Token: 0x06004F02 RID: 20226 RVA: 0x001ACAAE File Offset: 0x001AACAE
	public static bool operator !=(double a, MathHelperClass b)
	{
		return !(a == b);
	}

	// Token: 0x06004F03 RID: 20227 RVA: 0x001ACABA File Offset: 0x001AACBA
	public static double Abs(MathHelperClass a)
	{
		return Math.Sqrt(a.Im * a.Im + a.Re * a.Re);
	}

	// Token: 0x06004F04 RID: 20228 RVA: 0x003C0E30 File Offset: 0x003BF030
	public static MathHelperClass Inv(MathHelperClass a)
	{
		return new MathHelperClass(a.Re / (a.Re * a.Re + a.Im * a.Im), -a.Im / (a.Re * a.Re + a.Im * a.Im));
	}

	// Token: 0x06004F05 RID: 20229 RVA: 0x001ACADC File Offset: 0x001AACDC
	public static MathHelperClass Tan(MathHelperClass a)
	{
		return MathHelperClass.Sin(a) / MathHelperClass.Cos(a);
	}

	// Token: 0x06004F06 RID: 20230 RVA: 0x001ACAEF File Offset: 0x001AACEF
	public static MathHelperClass Cosh(MathHelperClass a)
	{
		return (MathHelperClass.Exp(a) + MathHelperClass.Exp(-a)) / 2.0;
	}

	// Token: 0x06004F07 RID: 20231 RVA: 0x001ACB15 File Offset: 0x001AAD15
	public static MathHelperClass Sinh(MathHelperClass a)
	{
		return (MathHelperClass.Exp(a) - MathHelperClass.Exp(-a)) / 2.0;
	}

	// Token: 0x06004F08 RID: 20232 RVA: 0x003C0E88 File Offset: 0x003BF088
	public static MathHelperClass Tanh(MathHelperClass a)
	{
		return (MathHelperClass.Exp(2.0 * a) - 1.0) / (MathHelperClass.Exp(2.0 * a) + 1.0);
	}

	// Token: 0x06004F09 RID: 20233 RVA: 0x003C0EE0 File Offset: 0x003BF0E0
	public static MathHelperClass Coth(MathHelperClass a)
	{
		return (MathHelperClass.Exp(2.0 * a) + 1.0) / (MathHelperClass.Exp(2.0 * a) - 1.0);
	}

	// Token: 0x06004F0A RID: 20234 RVA: 0x001ACB3B File Offset: 0x001AAD3B
	public static MathHelperClass Sech(MathHelperClass a)
	{
		return MathHelperClass.Inv(MathHelperClass.Cosh(a));
	}

	// Token: 0x06004F0B RID: 20235 RVA: 0x001ACB48 File Offset: 0x001AAD48
	public static MathHelperClass Csch(MathHelperClass a)
	{
		return MathHelperClass.Inv(MathHelperClass.Sinh(a));
	}

	// Token: 0x06004F0C RID: 20236 RVA: 0x001ACB55 File Offset: 0x001AAD55
	public static MathHelperClass Cot(MathHelperClass a)
	{
		return MathHelperClass.Cos(a) / MathHelperClass.Sin(a);
	}

	// Token: 0x06004F0D RID: 20237 RVA: 0x001ACB68 File Offset: 0x001AAD68
	public static MathHelperClass Conj(MathHelperClass a)
	{
		return new MathHelperClass(a.Re, -a.Im);
	}

	// Token: 0x06004F0E RID: 20238 RVA: 0x001ACB7C File Offset: 0x001AAD7C
	public static MathHelperClass Sqrt(double d)
	{
		if (d >= 0.0)
		{
			return new MathHelperClass(Math.Sqrt(d));
		}
		return new MathHelperClass(0.0, Math.Sqrt(-d));
	}

	// Token: 0x06004F0F RID: 20239 RVA: 0x001ACBAB File Offset: 0x001AADAB
	public static MathHelperClass Sqrt(MathHelperClass a)
	{
		return MathHelperClass.Pow(a, 0.5);
	}

	// Token: 0x06004F10 RID: 20240 RVA: 0x001ACBBC File Offset: 0x001AADBC
	public static MathHelperClass Exp(MathHelperClass a)
	{
		return new MathHelperClass(Math.Exp(a.Re) * Math.Cos(a.Im), Math.Exp(a.Re) * Math.Sin(a.Im));
	}

	// Token: 0x06004F11 RID: 20241 RVA: 0x001ACBF1 File Offset: 0x001AADF1
	public static MathHelperClass Log(MathHelperClass a)
	{
		return new MathHelperClass(Math.Log(MathHelperClass.Abs(a)), MathHelperClass.Arg(a));
	}

	// Token: 0x06004F12 RID: 20242 RVA: 0x003C0F38 File Offset: 0x003BF138
	public static double Arg(MathHelperClass a)
	{
		if (a.Re >= 0.0)
		{
			return Math.Atan(a.Im / a.Re);
		}
		if (a.Im < 0.0)
		{
			return Math.Atan(a.Im / a.Re) - 3.141592653589793;
		}
		return 3.141592653589793 - Math.Atan(-a.Im / a.Re);
	}

	// Token: 0x06004F13 RID: 20243 RVA: 0x001ACC09 File Offset: 0x001AAE09
	public static MathHelperClass Cos(MathHelperClass a)
	{
		return 0.5 * (MathHelperClass.Exp(MathHelperClass.I * a) + MathHelperClass.Exp(-MathHelperClass.I * a));
	}

	// Token: 0x06004F14 RID: 20244 RVA: 0x003C0FB4 File Offset: 0x003BF1B4
	public static MathHelperClass Sin(MathHelperClass a)
	{
		return (MathHelperClass.Exp(MathHelperClass.I * a) - MathHelperClass.Exp(-MathHelperClass.I * a)) / (2.0 * MathHelperClass.I);
	}

	// Token: 0x06004F15 RID: 20245 RVA: 0x001ACC43 File Offset: 0x001AAE43
	public static MathHelperClass Pow(MathHelperClass a, MathHelperClass b)
	{
		return MathHelperClass.Exp(b * MathHelperClass.Log(a));
	}

	// Token: 0x06004F16 RID: 20246 RVA: 0x001ACC56 File Offset: 0x001AAE56
	public static MathHelperClass Pow(double a, MathHelperClass b)
	{
		return MathHelperClass.Exp(b * Math.Log(a));
	}

	// Token: 0x06004F17 RID: 20247 RVA: 0x001ACC69 File Offset: 0x001AAE69
	public static MathHelperClass Pow(MathHelperClass a, double b)
	{
		return MathHelperClass.Exp(b * MathHelperClass.Log(a));
	}

	// Token: 0x06004F18 RID: 20248 RVA: 0x003C1004 File Offset: 0x003BF204
	public override string ToString()
	{
		if (this == MathHelperClass.Zero)
		{
			return "0";
		}
		string str;
		if (this.Im < 0.0)
		{
			if (this.Re == 0.0)
			{
				str = "-";
			}
			else
			{
				str = " - ";
			}
		}
		else if (this.Im > 0.0 && this.Re != 0.0)
		{
			str = " + ";
		}
		else
		{
			str = "";
		}
		string str2;
		if (this.Re == 0.0)
		{
			str2 = "";
		}
		else
		{
			str2 = this.Re.ToString();
		}
		string str3;
		if (this.Im == 0.0)
		{
			str3 = "";
		}
		else
		{
			if (this.Im != -1.0)
			{
				if (this.Im != 1.0)
				{
					str3 = Math.Abs(this.Im).ToString() + "i";
					goto IL_100;
				}
			}
			str3 = "i";
		}
		IL_100:
		return str2 + str + str3;
	}

	// Token: 0x06004F19 RID: 20249 RVA: 0x003C111C File Offset: 0x003BF31C
	public string ToString(string format)
	{
		if (this == MathHelperClass.Zero)
		{
			return "0";
		}
		if (double.IsInfinity(this.Re) || double.IsInfinity(this.Im))
		{
			return "oo";
		}
		if (!double.IsNaN(this.Re) && !double.IsNaN(this.Im))
		{
			string text = Math.Abs(this.Im).ToString(format);
			string text2 = this.Re.ToString(format);
			string str;
			if (text.StartsWith("-"))
			{
				if (text2 == "0")
				{
					str = "-";
				}
				else
				{
					str = " - ";
				}
			}
			else if (text != "0" && text2 != "0")
			{
				str = " + ";
			}
			else
			{
				str = "";
			}
			string str2;
			if (text == "0")
			{
				str2 = "";
			}
			else if (text == "1")
			{
				str2 = "i";
			}
			else
			{
				str2 = text + "i";
			}
			string str3;
			if (text2 == "0")
			{
				if (text != "0")
				{
					str3 = "";
				}
				else
				{
					str3 = "0";
				}
			}
			else
			{
				str3 = text2;
			}
			return str3 + str + str2;
		}
		return "?";
	}

	// Token: 0x06004F1A RID: 20250 RVA: 0x001ACC7C File Offset: 0x001AAE7C
	public override bool Equals(object obj)
	{
		return obj.ToString() == this.ToString();
	}

	// Token: 0x06004F1B RID: 20251 RVA: 0x001ACC8F File Offset: 0x001AAE8F
	public override int GetHashCode()
	{
		return -1;
	}

	// Token: 0x06004F1C RID: 20252 RVA: 0x001ACC92 File Offset: 0x001AAE92
	public bool IsReal()
	{
		return this.Im == 0.0;
	}

	// Token: 0x06004F1D RID: 20253 RVA: 0x001ACCA5 File Offset: 0x001AAEA5
	public bool IsImaginary()
	{
		return this.Re == 0.0;
	}

	// Token: 0x04004620 RID: 17952
	[NonSerialized]
	public double Double_0;

	// Token: 0x04004621 RID: 17953
	[NonSerialized]
	public double Double_1;
}
