using System;
using ComponentAce.Compression.Libs.zlib;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F30 RID: 3888
	public abstract class AbstractGameSession : AbstractSession
	{
		// Token: 0x060079BD RID: 31165 RVA: 0x001C9674 File Offset: 0x001C7874
		public static T Create<T>(Transform parent, string name, string profileId, string token) where T : AbstractGameSession
		{
			return AbstractSession.CreateSession<T>(parent, name, profileId, token);
		}

		// Token: 0x060079BE RID: 31166 RVA: 0x001C967F File Offset: 0x001C787F
		public AbstractGameSession()
		{
		}

		// Token: 0x0200288F RID: 10383
		public class Class1098 : GInterface382
		{
			// Token: 0x06012099 RID: 73881 RVA: 0x0067A834 File Offset: 0x00678A34
			public void Deserialize(EFTReaderClass reader)
			{
				this.String_0 = reader.ReadString();
				this.String_1 = reader.ReadString();
				this.Bool_0 = reader.ReadBool();
				this.Byte_0 = reader.ReadBytesAndSize();
				this.Int_0 = reader.ReadInt();
				this.String_2 = reader.ReadString();
			}

			// Token: 0x0601209A RID: 73882 RVA: 0x0067A88C File Offset: 0x00678A8C
			public void Serialize(EFTWriterClass writer)
			{
				writer.WriteString(this.String_0);
				writer.WriteString(this.String_1);
				writer.WriteBool(this.Bool_0);
				writer.WriteBytesAndSize(this.Byte_0);
				writer.WriteInt(this.Int_0);
				writer.WriteString(this.String_2);
			}

			// Token: 0x0400E8F6 RID: 59638
			[NonSerialized]
			public string String_0;

			// Token: 0x0400E8F7 RID: 59639
			[NonSerialized]
			public string String_1;

			// Token: 0x0400E8F8 RID: 59640
			[NonSerialized]
			public bool Bool_0;

			// Token: 0x0400E8F9 RID: 59641
			[NonSerialized]
			public byte[] Byte_0;

			// Token: 0x0400E8FA RID: 59642
			[NonSerialized]
			public int Int_0;

			// Token: 0x0400E8FB RID: 59643
			[NonSerialized]
			public string String_2;
		}

		// Token: 0x02002890 RID: 10384
		public class Class1099 : GInterface382
		{
			// Token: 0x0601209C RID: 73884 RVA: 0x0067A8E4 File Offset: 0x00678AE4
			public void Deserialize(EFTReaderClass reader)
			{
				this.TracerId = reader.ReadByte();
				ushort num = reader.ReadUShort();
				if (num == 0)
				{
					return;
				}
				this.Context = new string[(int)num];
				for (int i = 0; i < (int)num; i++)
				{
					byte[] bytes = reader.ReadBytesAndSize();
					this.Context[i] = SimpleZlib.Decompress(bytes, null);
				}
			}

			// Token: 0x0601209D RID: 73885 RVA: 0x0067A938 File Offset: 0x00678B38
			public void Serialize(EFTWriterClass writer)
			{
				writer.WriteByte(this.TracerId);
				string[] context = this.Context;
				ushort num = (ushort)((context != null) ? context.Length : 0);
				writer.WriteUShort(num);
				if (num <= 0)
				{
					return;
				}
				string[] context2 = this.Context;
				for (int i = 0; i < context2.Length; i++)
				{
					byte[] buffer = SimpleZlib.CompressToBytes(context2[i] ?? "", 9, null);
					writer.WriteBytesAndSize(buffer);
				}
			}

			// Token: 0x0400E8FC RID: 59644
			public byte TracerId;

			// Token: 0x0400E8FD RID: 59645
			public string[] Context;
		}

		// Token: 0x02002891 RID: 10385
		public class Class1100 : AbstractGameSession.Class1099
		{
			// Token: 0x0601209F RID: 73887 RVA: 0x0023C0D3 File Offset: 0x0023A2D3
			public new void Deserialize(EFTReaderClass reader)
			{
				this.Message = reader.ReadString();
				base.Deserialize(reader);
			}

			// Token: 0x060120A0 RID: 73888 RVA: 0x0023C0E8 File Offset: 0x0023A2E8
			public new void Serialize(EFTWriterClass writer)
			{
				writer.WriteString(this.Message);
				base.Serialize(writer);
			}

			// Token: 0x0400E8FE RID: 59646
			public string Message;
		}

		// Token: 0x02002892 RID: 10386
		public class Class1101 : AbstractGameSession.Class1099
		{
			// Token: 0x060120A2 RID: 73890 RVA: 0x0023C105 File Offset: 0x0023A305
			public new void Deserialize(EFTReaderClass reader)
			{
				this.Code = (ETraceCode)reader.ReadByte();
				base.Deserialize(reader);
			}

			// Token: 0x060120A3 RID: 73891 RVA: 0x0023C11A File Offset: 0x0023A31A
			public new void Serialize(EFTWriterClass writer)
			{
				writer.WriteByte((byte)this.Code);
				base.Serialize(writer);
			}

			// Token: 0x0400E8FF RID: 59647
			public ETraceCode Code;
		}

		// Token: 0x02002893 RID: 10387
		public class Class1102 : GInterface382
		{
			// Token: 0x060120A5 RID: 73893 RVA: 0x0067A9A0 File Offset: 0x00678BA0
			public void Deserialize(EFTReaderClass reader)
			{
				this.Bool_0 = reader.ReadBool();
				this.Bool_1 = reader.ReadBool();
				this.GameDateTime_0 = GameDateTime.Deserialize(reader);
				this.Byte_0 = reader.ReadBytesAndSize();
				this.Byte_1 = reader.ReadBytesAndSize();
				this.Byte_2 = reader.ReadBytesAndSize();
				this.Eseason_0 = (ESeason)reader.ReadByte();
				this.SeasonsSettingsClass = new SeasonsSettingsClass();
				this.SeasonsSettingsClass.Deserialize(reader);
				this.Bool_2 = reader.ReadBool();
				this.EmemberCategory_0 = (EMemberCategory)reader.ReadInt();
				this.Float_0 = reader.ReadFloat();
				this.Byte_3 = reader.ReadBytesAndSize();
				this.Byte_4 = reader.ReadBytesAndSize();
				Vector3 min = reader.ReadVector3();
				Vector3 max = reader.ReadVector3();
				this.Bounds_0 = new Bounds
				{
					min = min,
					max = max
				};
				this.Ushort_0 = reader.ReadUShort();
				this.EnetLogsLevel_0 = (ENetLogsLevel)reader.ReadByte();
				this.Gclass639_0 = GClass639.Deserialize(reader);
				this.Bool_3 = reader.ReadBool();
				if (this.Bool_3)
				{
					this.Config_0.Deserialize(reader);
				}
				if (reader.ReadBool())
				{
					this.VoipSettingsClass = new VoipSettingsClass();
					this.VoipSettingsClass.Deserialize(reader);
				}
			}

			// Token: 0x060120A6 RID: 73894 RVA: 0x0067AAE4 File Offset: 0x00678CE4
			public void Serialize(EFTWriterClass writer)
			{
				writer.WriteBool(this.Bool_0);
				writer.WriteBool(this.Bool_1);
				this.GameDateTime_0.Serialize(writer, true);
				writer.WriteBytesAndSize(this.Byte_0);
				writer.WriteBytesAndSize(this.Byte_1);
				writer.WriteBytesAndSize(this.Byte_2);
				writer.WriteByte((byte)this.Eseason_0);
				this.SeasonsSettingsClass.Serialize(writer);
				writer.WriteBool(this.Bool_2);
				writer.WriteInt((int)this.EmemberCategory_0);
				writer.WriteFloat(this.Float_0);
				writer.WriteBytesAndSize(this.Byte_3);
				writer.WriteBytesAndSize(this.Byte_4);
				writer.WriteVector3(this.Bounds_0.min);
				writer.WriteVector3(this.Bounds_0.max);
				writer.WriteUShort(this.Ushort_0);
				writer.WriteByte((byte)this.EnetLogsLevel_0);
				this.Gclass639_0.Serialize(writer);
				writer.WriteBool(this.Bool_3);
				if (this.Bool_3)
				{
					this.Config_0.Serialize(writer);
				}
				writer.WriteBool(this.VoipSettingsClass != null);
				VoipSettingsClass voipSettingsClass = this.VoipSettingsClass;
				if (voipSettingsClass == null)
				{
					return;
				}
				voipSettingsClass.Serialize(writer);
			}

			// Token: 0x0400E900 RID: 59648
			[NonSerialized]
			public bool Bool_0;

			// Token: 0x0400E901 RID: 59649
			[NonSerialized]
			public bool Bool_1;

			// Token: 0x0400E902 RID: 59650
			[NonSerialized]
			public GameDateTime GameDateTime_0;

			// Token: 0x0400E903 RID: 59651
			[NonSerialized]
			public byte[] Byte_0;

			// Token: 0x0400E904 RID: 59652
			[NonSerialized]
			public byte[] Byte_1;

			// Token: 0x0400E905 RID: 59653
			[NonSerialized]
			public byte[] Byte_2;

			// Token: 0x0400E906 RID: 59654
			[NonSerialized]
			public ESeason Eseason_0;

			// Token: 0x0400E907 RID: 59655
			[NonSerialized]
			public SeasonsSettingsClass SeasonsSettingsClass;

			// Token: 0x0400E908 RID: 59656
			[NonSerialized]
			public bool Bool_2;

			// Token: 0x0400E909 RID: 59657
			[NonSerialized]
			public EMemberCategory EmemberCategory_0;

			// Token: 0x0400E90A RID: 59658
			[NonSerialized]
			public float Float_0;

			// Token: 0x0400E90B RID: 59659
			[NonSerialized]
			public byte[] Byte_3;

			// Token: 0x0400E90C RID: 59660
			[NonSerialized]
			public byte[] Byte_4;

			// Token: 0x0400E90D RID: 59661
			[NonSerialized]
			public Bounds Bounds_0;

			// Token: 0x0400E90E RID: 59662
			[NonSerialized]
			public ushort Ushort_0;

			// Token: 0x0400E90F RID: 59663
			[NonSerialized]
			public ENetLogsLevel EnetLogsLevel_0;

			// Token: 0x0400E910 RID: 59664
			[NonSerialized]
			public GClass639 Gclass639_0;

			// Token: 0x0400E911 RID: 59665
			[NonSerialized]
			public bool Bool_3;

			// Token: 0x0400E912 RID: 59666
			[NonSerialized]
			public GClass2175.Config Config_0 = new GClass2175.Config();

			// Token: 0x0400E913 RID: 59667
			[NonSerialized]
			public VoipSettingsClass VoipSettingsClass;
		}

		// Token: 0x02002894 RID: 10388
		public class Class1103 : GInterface382
		{
			// Token: 0x060120A8 RID: 73896 RVA: 0x0023C14A File Offset: 0x0023A34A
			public void Deserialize(EFTReaderClass reader)
			{
				this.Int_4 = reader.ReadInt();
			}

			// Token: 0x060120A9 RID: 73897 RVA: 0x0023C158 File Offset: 0x0023A358
			public void Serialize(EFTWriterClass writer)
			{
				writer.WriteInt(this.Int_4);
			}

			// Token: 0x0400E914 RID: 59668
			[NonSerialized]
			public const int Int_0 = 100500;

			// Token: 0x0400E915 RID: 59669
			[NonSerialized]
			public const int Int_1 = 100501;

			// Token: 0x0400E916 RID: 59670
			[NonSerialized]
			public const int Int_2 = 100502;

			// Token: 0x0400E917 RID: 59671
			[NonSerialized]
			public const int Int_3 = 100503;

			// Token: 0x0400E918 RID: 59672
			[NonSerialized]
			public int Int_4;
		}

		// Token: 0x02002895 RID: 10389
		public class Class1104 : GInterface382
		{
			// Token: 0x060120AB RID: 73899 RVA: 0x0023C16E File Offset: 0x0023A36E
			public void Deserialize(EFTReaderClass reader)
			{
				this.Float_0 = reader.ReadFloat();
			}

			// Token: 0x060120AC RID: 73900 RVA: 0x0023C17C File Offset: 0x0023A37C
			public void Serialize(EFTWriterClass writer)
			{
				writer.WriteFloat(this.Float_0);
			}

			// Token: 0x0400E919 RID: 59673
			[NonSerialized]
			public float Float_0;
		}

		// Token: 0x02002896 RID: 10390
		public class Class1105 : GInterface382
		{
			// Token: 0x060120AE RID: 73902 RVA: 0x0023C192 File Offset: 0x0023A392
			public void Serialize(EFTWriterClass writer)
			{
				writer.WriteBytesAndSize(this.Byte_0);
			}

			// Token: 0x060120AF RID: 73903 RVA: 0x0023C1A0 File Offset: 0x0023A3A0
			public void Deserialize(EFTReaderClass reader)
			{
				this.Byte_0 = reader.ReadBytesAndSize();
			}

			// Token: 0x0400E91A RID: 59674
			[NonSerialized]
			public byte[] Byte_0;
		}

		// Token: 0x02002897 RID: 10391
		public class Class1106 : GInterface382
		{
			// Token: 0x060120B1 RID: 73905 RVA: 0x0023C1B6 File Offset: 0x0023A3B6
			public void Deserialize(EFTReaderClass reader)
			{
				this.Int_0 = reader.ReadInt();
				this.Byte_0 = reader.ReadBytesAndSize();
				this.Byte_1 = reader.ReadBytesAndSize();
			}

			// Token: 0x060120B2 RID: 73906 RVA: 0x0023C1DC File Offset: 0x0023A3DC
			public void Serialize(EFTWriterClass writer)
			{
				writer.WriteInt(this.Int_0);
				writer.WriteBytesAndSize(this.Byte_0, 0, this.Byte_0.Length);
				writer.WriteBytesAndSize(this.Byte_1, 0, this.Byte_1.Length);
			}

			// Token: 0x0400E91B RID: 59675
			[NonSerialized]
			public int Int_0;

			// Token: 0x0400E91C RID: 59676
			[NonSerialized]
			public byte[] Byte_0;

			// Token: 0x0400E91D RID: 59677
			[NonSerialized]
			public byte[] Byte_1;
		}

		// Token: 0x02002898 RID: 10392
		public class Class1107 : GInterface382
		{
			// Token: 0x060120B4 RID: 73908 RVA: 0x0023C21C File Offset: 0x0023A41C
			public void Deserialize(EFTReaderClass reader)
			{
				this.String_0 = reader.ReadString();
				this.Int_0 = reader.ReadInt();
				this.Float_0 = reader.ReadFloat();
			}

			// Token: 0x060120B5 RID: 73909 RVA: 0x0023C242 File Offset: 0x0023A442
			public void Serialize(EFTWriterClass writer)
			{
				writer.WriteString(this.String_0);
				writer.WriteInt(this.Int_0);
				writer.WriteFloat(this.Float_0);
			}

			// Token: 0x0400E91E RID: 59678
			[NonSerialized]
			public string String_0;

			// Token: 0x0400E91F RID: 59679
			[NonSerialized]
			public int Int_0;

			// Token: 0x0400E920 RID: 59680
			[NonSerialized]
			public float Float_0;
		}
	}
}
