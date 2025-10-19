using System;
using System.Collections.Generic;

// Token: 0x02001755 RID: 5973
public abstract class GClass2893<T> : SortedList<byte, T>, GInterface382 where T : GInterface382
{
	// Token: 0x0600BBDE RID: 48094 RVA: 0x001F4687 File Offset: 0x001F2887
	public GClass2893(int capacity) : base(capacity)
	{
	}

	// Token: 0x0600BBDF RID: 48095 RVA: 0x0052D7F4 File Offset: 0x0052B9F4
	public void Serialize(EFTWriterClass writer)
	{
		IEnumerator<KeyValuePair<byte, T>> enumerator = base.GetEnumerator();
		this.WriteFields(writer);
		this.WriteCount(writer);
		if (!enumerator.MoveNext())
		{
			return;
		}
		KeyValuePair<byte, T> keyValuePair = enumerator.Current;
		this.WriterIndex(writer, keyValuePair.Key);
		keyValuePair = enumerator.Current;
		this.WriterValue(writer, keyValuePair.Value);
		keyValuePair = enumerator.Current;
		byte key = keyValuePair.Key;
		while (enumerator.MoveNext())
		{
			keyValuePair = enumerator.Current;
			this.WriterIndex(writer, keyValuePair.Key - key);
			keyValuePair = enumerator.Current;
			this.WriterValue(writer, keyValuePair.Value);
			keyValuePair = enumerator.Current;
			key = keyValuePair.Key;
		}
	}

	// Token: 0x0600BBE0 RID: 48096 RVA: 0x0052D8A0 File Offset: 0x0052BAA0
	public void Deserialize(EFTReaderClass reader)
	{
		this.ReadFields(reader);
		int num = this.ReadCount(reader);
		byte b = 0;
		for (int i = 0; i < num; i++)
		{
			if (i == 0)
			{
				byte key;
				b = (key = this.ReadIndex(reader));
				T value = this.ReadValue(reader);
				base.Add(key, value);
			}
			else
			{
				byte key2;
				b = (key2 = this.ReadIndex(reader) + b);
				T value2 = this.ReadValue(reader);
				base.Add(key2, value2);
			}
		}
	}

	// Token: 0x0600BBE1 RID: 48097 RVA: 0x001F4690 File Offset: 0x001F2890
	public virtual void WriteFields(EFTWriterClass writer)
	{
	}

	// Token: 0x0600BBE2 RID: 48098 RVA: 0x001F4692 File Offset: 0x001F2892
	public void WriteCount(EFTWriterClass writer)
	{
		writer.WriteByte((byte)base.Count);
	}

	// Token: 0x0600BBE3 RID: 48099 RVA: 0x001F46A1 File Offset: 0x001F28A1
	public void WriteCount(EFTWriterClass writer, int value)
	{
		writer.WriteByte((byte)value);
	}

	// Token: 0x0600BBE4 RID: 48100 RVA: 0x001F46AB File Offset: 0x001F28AB
	public void WriterIndex(EFTWriterClass writer, byte value)
	{
		writer.WriteByte(value);
	}

	// Token: 0x0600BBE5 RID: 48101 RVA: 0x001F46B4 File Offset: 0x001F28B4
	public virtual void WriterValue(EFTWriterClass writer, T value)
	{
		value.Serialize(writer);
	}

	// Token: 0x0600BBE6 RID: 48102 RVA: 0x001F46C4 File Offset: 0x001F28C4
	public virtual void ReadFields(EFTReaderClass reader)
	{
	}

	// Token: 0x0600BBE7 RID: 48103 RVA: 0x001F46C6 File Offset: 0x001F28C6
	public int ReadCount(EFTReaderClass reader)
	{
		return (int)reader.ReadByte();
	}

	// Token: 0x0600BBE8 RID: 48104 RVA: 0x001F46CE File Offset: 0x001F28CE
	public byte ReadIndex(EFTReaderClass reader)
	{
		return reader.ReadByte();
	}

	// Token: 0x0600BBE9 RID: 48105 RVA: 0x0052D90C File Offset: 0x0052BB0C
	public virtual T ReadValue(EFTReaderClass reader)
	{
		T result = this.CreateInstanceValue();
		result.Deserialize(reader);
		return result;
	}

	// Token: 0x0600BBEA RID: 48106
	public abstract T CreateInstanceValue();
}
