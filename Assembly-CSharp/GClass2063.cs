using System;
using System.ComponentModel;
using System.Globalization;
using EFT;

// Token: 0x0200106A RID: 4202
public class GClass2063 : TypeConverter
{
	// Token: 0x06008412 RID: 33810 RVA: 0x001CFECF File Offset: 0x001CE0CF
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
	}

	// Token: 0x06008413 RID: 33811 RVA: 0x00487724 File Offset: 0x00485924
	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		string text = value as string;
		if (text != null)
		{
			return new MongoID(text);
		}
		return base.ConvertFrom(context, culture, value);
	}
}
