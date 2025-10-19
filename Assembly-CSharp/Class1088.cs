using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000EF0 RID: 3824
public class Class1088 : Class1087
{
	// Token: 0x0600765A RID: 30298 RVA: 0x004585D8 File Offset: 0x004567D8
	public Class1088()
	{
		this.mColumns = new Class1073();
		this.mRows = new Class1074();
		this.mColumns.NameChanged += this.method_3;
		this.mRows.NameChanged += this.method_2;
		this.mColumns.OrderChanged += this.mRows_OrderChanged;
		this.mRows.OrderChanged += this.mRows_OrderChanged;
		this.mColumns.ItemRemoved += this.method_11;
		this.mRows.ItemRemoved += this.method_10;
	}

	// Token: 0x0600765B RID: 30299 RVA: 0x001C79B6 File Offset: 0x001C5BB6
	public void method_2(string arg1, GInterface163 arg2)
	{
	}

	// Token: 0x0600765C RID: 30300 RVA: 0x001C79B8 File Offset: 0x001C5BB8
	public void method_3(string arg1, GInterface163 arg2)
	{
	}

	// Token: 0x170010B0 RID: 4272
	// (get) Token: 0x0600765D RID: 30301 RVA: 0x001C79BA File Offset: 0x001C5BBA
	// (set) Token: 0x0600765E RID: 30302 RVA: 0x001C79C2 File Offset: 0x001C5BC2
	public bool SuspendEvents
	{
		get
		{
			return this.Bool_1;
		}
		set
		{
			if (this.Bool_1 && !value && this.Bool_0)
			{
				base.method_0();
				this.Bool_0 = false;
			}
			this.Bool_1 = value;
		}
	}

	// Token: 0x170010B1 RID: 4273
	// (get) Token: 0x0600765F RID: 30303 RVA: 0x001C79EB File Offset: 0x001C5BEB
	public override Class1073 Columns
	{
		get
		{
			return this.mColumns;
		}
	}

	// Token: 0x170010B2 RID: 4274
	// (get) Token: 0x06007660 RID: 30304 RVA: 0x001C79F3 File Offset: 0x001C5BF3
	public override Class1074 Rows
	{
		get
		{
			return this.mRows;
		}
	}

	// Token: 0x06007661 RID: 30305 RVA: 0x001C79FB File Offset: 0x001C5BFB
	public void mRows_OrderChanged(object sender, EventArgs e)
	{
		this.Double_0 = null;
		this.Dictionary_1.Clear();
		if (!this.Bool_1)
		{
			base.method_0();
			return;
		}
		this.Bool_0 = true;
	}

	// Token: 0x06007662 RID: 30306 RVA: 0x004586A4 File Offset: 0x004568A4
	public void method_4()
	{
		this.Nullable_0 = null;
		this.Nullable_1 = null;
		KeyValuePair<Class1088.Struct272, double>? keyValuePair = null;
		KeyValuePair<Class1088.Struct272, double>? keyValuePair2 = null;
		foreach (KeyValuePair<Class1088.Struct272, double> value in this.Dictionary_0)
		{
			if (keyValuePair == null || keyValuePair.Value.Value < value.Value)
			{
				keyValuePair = new KeyValuePair<Class1088.Struct272, double>?(value);
			}
			if (keyValuePair2 == null || keyValuePair2.Value.Value > value.Value)
			{
				keyValuePair2 = new KeyValuePair<Class1088.Struct272, double>?(value);
			}
		}
		if (keyValuePair != null)
		{
			this.Nullable_0 = new KeyValuePair<Class1088.Struct272, double>?(keyValuePair.Value);
		}
		if (keyValuePair2 != null)
		{
			this.Nullable_1 = new KeyValuePair<Class1088.Struct272, double>?(keyValuePair2.Value);
		}
	}

	// Token: 0x06007663 RID: 30307 RVA: 0x001C7A25 File Offset: 0x001C5C25
	public void Clear()
	{
		this.Columns.Clear();
		this.Rows.Clear();
	}

	// Token: 0x06007664 RID: 30308 RVA: 0x004587A4 File Offset: 0x004569A4
	public void method_5()
	{
		this.Dictionary_1.Clear();
		for (int i = 0; i < this.mColumns.Count; i++)
		{
			Class1085 key = this.mColumns[i];
			this.Dictionary_1.Add(key, i);
		}
		for (int j = 0; j < this.mRows.Count; j++)
		{
			Class1086 key2 = this.mRows[j];
			this.Dictionary_1.Add(key2, j);
		}
		this.Double_0 = new double[this.mRows.Count, this.mColumns.Count];
		foreach (KeyValuePair<Class1088.Struct272, double> keyValuePair in this.Dictionary_0)
		{
			int num;
			int num2;
			if (this.Dictionary_1.TryGetValue(keyValuePair.Key.Column, out num) && this.Dictionary_1.TryGetValue(keyValuePair.Key.Row, out num2))
			{
				this.Double_0[num2, num] = keyValuePair.Value;
			}
		}
		this.method_4();
	}

	// Token: 0x06007665 RID: 30309 RVA: 0x004588DC File Offset: 0x00456ADC
	public bool method_6()
	{
		int num = this.mRows.Count * this.mColumns.Count;
		return this.Dictionary_0.Count < num;
	}

	// Token: 0x06007666 RID: 30310 RVA: 0x00458914 File Offset: 0x00456B14
	public double? method_7()
	{
		this.method_12();
		if (this.Nullable_0 == null)
		{
			return null;
		}
		double num;
		if (!this.Dictionary_0.TryGetValue(this.Nullable_0.Value.Key, out num))
		{
			return null;
		}
		if (this.method_6() && num < 0.0)
		{
			return new double?(0.0);
		}
		return new double?(num);
	}

	// Token: 0x06007667 RID: 30311 RVA: 0x00458994 File Offset: 0x00456B94
	public double? method_8()
	{
		this.method_12();
		if (this.Nullable_1 == null)
		{
			return null;
		}
		double num;
		if (!this.Dictionary_0.TryGetValue(this.Nullable_1.Value.Key, out num))
		{
			return null;
		}
		if (this.method_6() && num > 0.0)
		{
			return new double?(0.0);
		}
		return new double?(num);
	}

	// Token: 0x06007668 RID: 30312 RVA: 0x00458A14 File Offset: 0x00456C14
	public void method_9(GInterface163 item)
	{
		Dictionary<Class1088.Struct272, double> dictionary = new Dictionary<Class1088.Struct272, double>();
		foreach (KeyValuePair<Class1088.Struct272, double> keyValuePair in this.Dictionary_0)
		{
			if (!keyValuePair.Key.IsIn(item))
			{
				dictionary.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}
		this.Dictionary_0 = dictionary;
		this.Double_0 = null;
		if (!this.Bool_1)
		{
			base.method_0();
			return;
		}
		this.Bool_0 = true;
	}

	// Token: 0x06007669 RID: 30313 RVA: 0x001C7A3D File Offset: 0x001C5C3D
	public void method_10(Class1086 obj)
	{
		this.method_9(obj);
	}

	// Token: 0x0600766A RID: 30314 RVA: 0x001C7A46 File Offset: 0x001C5C46
	public void method_11(Class1085 obj)
	{
		this.method_9(obj);
	}

	// Token: 0x0600766B RID: 30315 RVA: 0x001C7A4F File Offset: 0x001C5C4F
	public void method_12()
	{
		if (this.Double_0 == null)
		{
			this.method_5();
		}
	}

	// Token: 0x0600766C RID: 30316 RVA: 0x001C7A5F File Offset: 0x001C5C5F
	public override double[,] getRawData()
	{
		this.method_12();
		return this.Double_0;
	}

	// Token: 0x0600766D RID: 30317 RVA: 0x00458AB4 File Offset: 0x00456CB4
	public bool method_13(Class1088.Struct272 element, double value)
	{
		bool flag = false;
		bool result = false;
		if (this.Nullable_0 != null && this.Nullable_0.Value.Value >= value)
		{
			if (this.Nullable_0.Value.Key == element)
			{
				flag = true;
			}
		}
		else
		{
			this.Nullable_0 = new KeyValuePair<Class1088.Struct272, double>?(new KeyValuePair<Class1088.Struct272, double>(element, value));
			result = true;
		}
		if (this.Nullable_1 != null && this.Nullable_1.Value.Value <= value)
		{
			if (this.Nullable_1.Value.Key == element)
			{
				flag = true;
			}
		}
		else
		{
			this.Nullable_1 = new KeyValuePair<Class1088.Struct272, double>?(new KeyValuePair<Class1088.Struct272, double>(element, value));
			result = true;
		}
		if (flag)
		{
			this.method_4();
			result = true;
		}
		return result;
	}

	// Token: 0x0600766E RID: 30318 RVA: 0x00458B80 File Offset: 0x00456D80
	public void method_14(Class1085 column, Class1086 row, double amount)
	{
		this.method_12();
		int num;
		if (!this.Dictionary_1.TryGetValue(column, out num))
		{
			throw new Exception0("value cannot be set");
		}
		int num2;
		if (!this.Dictionary_1.TryGetValue(row, out num2))
		{
			throw new Exception0("value cannot be set");
		}
		this.Double_0[num2, num] = amount;
		Class1088.Struct272 @struct = new Class1088.Struct272(row, column);
		double num3;
		if (!this.Dictionary_0.TryGetValue(@struct, out num3))
		{
			num3 = 0.0;
		}
		this.Dictionary_0[@struct] = amount;
		bool minMaxChanged = this.method_13(@struct, amount);
		if (!this.Bool_1)
		{
			base.method_1(new Class1087.EventArgs0(num2, num, 0.0, amount, minMaxChanged));
			return;
		}
		this.Bool_0 = true;
	}

	// Token: 0x0600766F RID: 30319 RVA: 0x00458C3C File Offset: 0x00456E3C
	public double method_15(Class1085 column, Class1086 row)
	{
		Class1088.Struct272 key = new Class1088.Struct272(row, column);
		double result;
		if (!this.Dictionary_0.TryGetValue(key, out result))
		{
			return 0.0;
		}
		return result;
	}

	// Token: 0x06007670 RID: 30320 RVA: 0x00458C70 File Offset: 0x00456E70
	public double GetValue(string ColumnName, string RowName)
	{
		Class1085 column = this.mColumns[ColumnName];
		Class1086 row = this.mRows[RowName];
		return this.method_15(column, row);
	}

	// Token: 0x06007671 RID: 30321 RVA: 0x00458CA0 File Offset: 0x00456EA0
	public double GetValue(string ColumnName, int rowIndex)
	{
		Class1085 column = this.mColumns[ColumnName];
		Class1086 row = this.mRows[rowIndex];
		return this.method_15(column, row);
	}

	// Token: 0x06007672 RID: 30322 RVA: 0x00458CD0 File Offset: 0x00456ED0
	public double GetValue(int columnIndex, int rowIndex)
	{
		Class1085 column = this.mColumns[columnIndex];
		Class1086 row = this.mRows[rowIndex];
		return this.method_15(column, row);
	}

	// Token: 0x06007673 RID: 30323 RVA: 0x001C7A6D File Offset: 0x001C5C6D
	public void AddLabel(string columnName, int rowIndex, string text)
	{
	}

	// Token: 0x06007674 RID: 30324 RVA: 0x00458D00 File Offset: 0x00456F00
	public void SetValue(string ColumnName, string RowName, double amount)
	{
		Class1085 column = this.mColumns[ColumnName];
		Class1086 row = this.mRows[RowName];
		this.method_14(column, row, amount);
	}

	// Token: 0x06007675 RID: 30325 RVA: 0x00458D30 File Offset: 0x00456F30
	public void SetValue(string ColumnName, int rowIndex, double amount)
	{
		Class1085 column = this.mColumns[ColumnName];
		Class1086 row = this.mRows[rowIndex];
		this.method_14(column, row, amount);
	}

	// Token: 0x06007676 RID: 30326 RVA: 0x00458D60 File Offset: 0x00456F60
	public void SetValue(int columnIndex, int rowIndex, double amount)
	{
		Class1085 column = this.mColumns[columnIndex];
		Class1086 row = this.mRows[rowIndex];
		this.method_14(column, row, amount);
	}

	// Token: 0x0400651B RID: 25883
	[NonSerialized]
	public Dictionary<Class1088.Struct272, double> Dictionary_0 = new Dictionary<Class1088.Struct272, double>();

	// Token: 0x0400651C RID: 25884
	[NonSerialized]
	public Dictionary<Class1084, int> Dictionary_1 = new Dictionary<Class1084, int>();

	// Token: 0x0400651D RID: 25885
	[NonSerialized]
	public KeyValuePair<Class1088.Struct272, double>? Nullable_0;

	// Token: 0x0400651E RID: 25886
	[NonSerialized]
	public KeyValuePair<Class1088.Struct272, double>? Nullable_1;

	// Token: 0x0400651F RID: 25887
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006520 RID: 25888
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04006521 RID: 25889
	[NonSerialized]
	public double[,] Double_0;

	// Token: 0x04006522 RID: 25890
	public Class1073 mColumns;

	// Token: 0x04006523 RID: 25891
	public Class1074 mRows;

	// Token: 0x02002875 RID: 10357
	public struct Struct272
	{
		// Token: 0x0601203D RID: 73789 RVA: 0x0023BC98 File Offset: 0x00239E98
		public Struct272(Class1086 row, Class1085 column)
		{
			this = default(Class1088.Struct272);
			this.Row = row;
			this.Column = column;
		}

		// Token: 0x0601203E RID: 73790 RVA: 0x0023BCAF File Offset: 0x00239EAF
		public bool IsIn(GInterface163 item)
		{
			if (this.Row != item)
			{
				if (this.Column != item)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0601203F RID: 73791 RVA: 0x0023BCC8 File Offset: 0x00239EC8
		public bool IsInRow(Class1086 row)
		{
			return row == this.Row;
		}

		// Token: 0x06012040 RID: 73792 RVA: 0x0023BCD3 File Offset: 0x00239ED3
		public bool IsInColumn(Class1085 column)
		{
			return column == this.Column;
		}

		// Token: 0x06012041 RID: 73793 RVA: 0x0023BCDE File Offset: 0x00239EDE
		public static bool operator ==(Class1088.Struct272 a, Class1088.Struct272 b)
		{
			return a.Equals(b);
		}

		// Token: 0x06012042 RID: 73794 RVA: 0x0023BCF3 File Offset: 0x00239EF3
		public static bool operator !=(Class1088.Struct272 a, Class1088.Struct272 b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06012043 RID: 73795 RVA: 0x0067A490 File Offset: 0x00678690
		public override bool Equals(object obj)
		{
			if (obj is Class1088.Struct272)
			{
				Class1088.Struct272 @struct = (Class1088.Struct272)obj;
				return @struct.Row == this.Row && @struct.Column == this.Column;
			}
			return base.Equals(obj);
		}

		// Token: 0x06012044 RID: 73796 RVA: 0x0023BD0B File Offset: 0x00239F0B
		public override int GetHashCode()
		{
			return this.Column.GetHashCode() ^ this.Row.GetHashCode();
		}

		// Token: 0x17002EEC RID: 12012
		// (get) Token: 0x06012045 RID: 73797 RVA: 0x0023BD24 File Offset: 0x00239F24
		// (set) Token: 0x06012046 RID: 73798 RVA: 0x0023BD2C File Offset: 0x00239F2C
		public Class1086 Row { readonly get; set; }

		// Token: 0x17002EED RID: 12013
		// (get) Token: 0x06012047 RID: 73799 RVA: 0x0023BD35 File Offset: 0x00239F35
		// (set) Token: 0x06012048 RID: 73800 RVA: 0x0023BD3D File Offset: 0x00239F3D
		public Class1085 Column { readonly get; set; }

		// Token: 0x0400E88F RID: 59535
		[CompilerGenerated]
		[NonSerialized]
		public Class1086 Class1086_0;

		// Token: 0x0400E890 RID: 59536
		[CompilerGenerated]
		[NonSerialized]
		public Class1085 Class1085_0;
	}
}
