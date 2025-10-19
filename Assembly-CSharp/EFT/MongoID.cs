using System;
using System.ComponentModel;
using System.IO;
using BitPacking;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001068 RID: 4200
	[JsonConverter(typeof(GClass2062))]
	[TypeConverter(typeof(GClass2063))]
	[GAttribute28("ReadMongoId", "WriteMongoId")]
	[Serializable]
	public readonly struct MongoID : IComparable<MongoID>, IEquatable<MongoID>
	{
		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x060083E2 RID: 33762 RVA: 0x001CFBAF File Offset: 0x001CDDAF
		public static uint UInt32_0
		{
			get
			{
				return Convert.ToUInt32(EFTDateTimeClass.UtcNowUnixInt);
			}
		}

		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x060083E3 RID: 33763 RVA: 0x001CFBBB File Offset: 0x001CDDBB
		public static ulong UInt64_0
		{
			get
			{
				return (ulong)((long)MongoID.Random.Next(0, int.MaxValue) << 8 ^ (long)MongoID.Random.Next(0, int.MaxValue));
			}
		}

		// Token: 0x060083E4 RID: 33764 RVA: 0x001CFBE2 File Offset: 0x001CDDE2
		public static MongoID Generate(bool newProcessId = true)
		{
			return new MongoID(newProcessId);
		}

		// Token: 0x060083E5 RID: 33765 RVA: 0x001CFBEA File Offset: 0x001CDDEA
		public static string smethod_0(uint timeStamp, ulong counter)
		{
			return timeStamp.ToString("X8").ToLower() + counter.ToString("X16").ToLower();
		}

		// Token: 0x060083E6 RID: 33766 RVA: 0x001CFC13 File Offset: 0x001CDE13
		public static uint smethod_1(string id)
		{
			return Convert.ToUInt32(id.Substring(0, 8), 16);
		}

		// Token: 0x060083E7 RID: 33767 RVA: 0x001CFC24 File Offset: 0x001CDE24
		public static ulong smethod_2(string id)
		{
			return Convert.ToUInt64(id.Substring(8, 16), 16);
		}

		// Token: 0x060083E8 RID: 33768 RVA: 0x00487388 File Offset: 0x00485588
		[JsonConstructor]
		public MongoID([JsonProperty("$value")] string id)
		{
			if (id == null || id.Length != 24)
			{
				throw new ArgumentOutOfRangeException("Critical MongoId error: incorrect length. Id: " + id);
			}
			this.TimeStamp = MongoID.smethod_1(id);
			this.Counter = MongoID.smethod_2(id);
			this.StringID = id;
			this.method_0();
		}

		// Token: 0x060083E9 RID: 33769 RVA: 0x001CFC36 File Offset: 0x001CDE36
		public MongoID(uint timeStamp, ulong counter)
		{
			this.TimeStamp = timeStamp;
			this.Counter = counter;
			this.StringID = null;
			this.StringID = this.method_1();
			this.method_0();
		}

		// Token: 0x060083EA RID: 33770 RVA: 0x001CFC5F File Offset: 0x001CDE5F
		public MongoID(EFTReaderClass reader)
		{
			this.TimeStamp = reader.ReadUInt();
			this.Counter = reader.ReadULong();
			this.StringID = null;
			this.StringID = this.method_1();
			this.method_0();
		}

		// Token: 0x060083EB RID: 33771 RVA: 0x001CFC92 File Offset: 0x001CDE92
		public MongoID(BinaryReader reader)
		{
			this.TimeStamp = reader.ReadUInt32();
			this.Counter = reader.ReadUInt64();
			this.StringID = null;
			this.StringID = this.method_1();
			this.method_0();
		}

		// Token: 0x060083EC RID: 33772 RVA: 0x004873E0 File Offset: 0x004855E0
		public MongoID(bool newProcessId)
		{
			this.TimeStamp = 0U;
			this.StringID = null;
			if (newProcessId)
			{
				this.Counter = MongoID.UInt64_0 << 24;
			}
			else
			{
				MongoID.NewIdCounter += 1U;
				this.Counter = (MongoID.ProcessId << 24) + (ulong)MongoID.NewIdCounter;
			}
			this.TimeStamp = MongoID.UInt32_0;
			this.StringID = this.method_1();
		}

		// Token: 0x060083ED RID: 33773 RVA: 0x00487448 File Offset: 0x00485648
		public MongoID(Profile profile)
		{
			this.StringID = null;
			this.TimeStamp = MongoID.UInt32_0;
			uint num = Convert.ToUInt32(profile.AccountId);
			uint num2 = Convert.ToUInt32(MongoID.Random.Next(0, 16777215));
			this.Counter = (4294967296UL | (ulong)num);
			this.Counter <<= 24;
			this.Counter |= (ulong)num2;
			this.StringID = this.method_1();
		}

		// Token: 0x060083EE RID: 33774 RVA: 0x004874C8 File Offset: 0x004856C8
		public MongoID(MongoID source, int increment, bool newTimestamp)
		{
			this.TimeStamp = (newTimestamp ? MongoID.UInt32_0 : source.TimeStamp);
			this.Counter = ((increment > 0) ? (source.Counter + (ulong)Convert.ToUInt32(increment)) : (source.Counter - (ulong)Convert.ToUInt32(Mathf.Abs(increment))));
			this.StringID = null;
			this.StringID = this.method_1();
		}

		// Token: 0x060083EF RID: 33775 RVA: 0x0048752C File Offset: 0x0048572C
		public MongoID(ISerializer stream)
		{
			if (stream.StreamMode == EBitStreamMode.Writing)
			{
				throw new Exception("Trying to read from a writing stream.");
			}
			this.TimeStamp = 0U;
			this.Counter = 0UL;
			stream.Serialize(ref this.TimeStamp);
			stream.Serialize(ref this.Counter);
			this.StringID = null;
			this.StringID = this.method_1();
			this.method_0();
		}

		// Token: 0x060083F0 RID: 33776 RVA: 0x00487594 File Offset: 0x00485794
		public void method_0()
		{
			ulong num = Convert.ToUInt64(this.Counter >> 24);
			if (MongoID.ProcessId != num)
			{
				return;
			}
			uint val = Convert.ToUInt32(this.Counter << 40 >> 40);
			MongoID.NewIdCounter = Math.Max(MongoID.NewIdCounter, val);
		}

		// Token: 0x060083F1 RID: 33777 RVA: 0x001CFCC5 File Offset: 0x001CDEC5
		public MongoID Next()
		{
			return new MongoID(this, 1, true);
		}

		// Token: 0x060083F2 RID: 33778 RVA: 0x001CFCD4 File Offset: 0x001CDED4
		public MongoID Add(int increment)
		{
			return new MongoID(this, increment, false);
		}

		// Token: 0x060083F3 RID: 33779 RVA: 0x004875DC File Offset: 0x004857DC
		public MongoID Combine(MongoID id)
		{
			uint timeStamp = this.TimeStamp ^ id.TimeStamp;
			ulong counter = this.Counter ^ id.Counter;
			return new MongoID(timeStamp, counter);
		}

		// Token: 0x060083F4 RID: 33780 RVA: 0x001CFCE3 File Offset: 0x001CDEE3
		public static MongoID Read(ISerializer stream)
		{
			return new MongoID(stream);
		}

		// Token: 0x060083F5 RID: 33781 RVA: 0x001CFCEB File Offset: 0x001CDEEB
		public static MongoID Read(EFTReaderClass reader)
		{
			return new MongoID(reader);
		}

		// Token: 0x060083F6 RID: 33782 RVA: 0x001CFCF3 File Offset: 0x001CDEF3
		public static MongoID Read(BinaryReader reader)
		{
			return new MongoID(reader);
		}

		// Token: 0x060083F7 RID: 33783 RVA: 0x001CFCFB File Offset: 0x001CDEFB
		public void Write(BinaryWriter writer)
		{
			writer.Write(this.TimeStamp);
			writer.Write(this.Counter);
		}

		// Token: 0x060083F8 RID: 33784 RVA: 0x0048760C File Offset: 0x0048580C
		public void Write(ISerializer stream)
		{
			if (stream.StreamMode == EBitStreamMode.Reading)
			{
				throw new Exception("Trying to write into a reading stream.");
			}
			uint timeStamp = this.TimeStamp;
			ulong counter = this.Counter;
			stream.Serialize(ref timeStamp);
			stream.Serialize(ref counter);
		}

		// Token: 0x060083F9 RID: 33785 RVA: 0x001CFD15 File Offset: 0x001CDF15
		public void Write(EFTWriterClass writer)
		{
			writer.WriteUInt(this.TimeStamp);
			writer.WriteULong(this.Counter);
		}

		// Token: 0x060083FA RID: 33786 RVA: 0x001CFD2F File Offset: 0x001CDF2F
		public bool Equals(MongoID other)
		{
			return this.TimeStamp == other.TimeStamp && this.Counter == other.Counter;
		}

		// Token: 0x060083FB RID: 33787 RVA: 0x001CFD4F File Offset: 0x001CDF4F
		public int CompareTo(MongoID other)
		{
			if (this == other)
			{
				return 0;
			}
			if (this > other)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x060083FC RID: 33788 RVA: 0x001CFD72 File Offset: 0x001CDF72
		public string method_1()
		{
			return MongoID.smethod_0(this.TimeStamp, this.Counter);
		}

		// Token: 0x060083FD RID: 33789 RVA: 0x001CFD85 File Offset: 0x001CDF85
		public override string ToString()
		{
			return this.StringID ?? string.Empty;
		}

		// Token: 0x060083FE RID: 33790 RVA: 0x0048764C File Offset: 0x0048584C
		public byte[] ToBytes()
		{
			byte[] array = new byte[12];
			for (int i = 0; i < 4; i++)
			{
				array[i] = (byte)(this.TimeStamp >> (3 - i) * 8);
			}
			for (int j = 0; j < 8; j++)
			{
				array[j + 4] = (byte)(this.Counter >> (7 - j) * 8);
			}
			return array;
		}

		// Token: 0x060083FF RID: 33791 RVA: 0x004876A4 File Offset: 0x004858A4
		public override bool Equals(object obj)
		{
			if (obj is MongoID)
			{
				MongoID a = (MongoID)obj;
				return a == this;
			}
			string text = obj as string;
			return text != null && this.EqualsToString(text);
		}

		// Token: 0x06008400 RID: 33792 RVA: 0x001CFD96 File Offset: 0x001CDF96
		public bool EqualsToString(string str)
		{
			return str.Equals(this.ToString(), StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06008401 RID: 33793 RVA: 0x004876E0 File Offset: 0x004858E0
		public override int GetHashCode()
		{
			uint num = Convert.ToUInt32(this.Counter >> 32) * 3637U;
			uint num2 = Convert.ToUInt32(this.Counter << 32 >> 32) * 5807U;
			return (int)(this.TimeStamp ^ num ^ num2);
		}

		// Token: 0x06008402 RID: 33794 RVA: 0x001CFDAB File Offset: 0x001CDFAB
		public static implicit operator string(MongoID mongoId)
		{
			return mongoId.ToString();
		}

		// Token: 0x06008403 RID: 33795 RVA: 0x001CFDBA File Offset: 0x001CDFBA
		public static implicit operator MongoID(string id)
		{
			return new MongoID(id);
		}

		// Token: 0x06008404 RID: 33796 RVA: 0x001CFDC2 File Offset: 0x001CDFC2
		public static implicit operator MongoID?(string id)
		{
			return new MongoID?(string.IsNullOrEmpty(id) ? null : new MongoID(id));
		}

		// Token: 0x06008405 RID: 33797 RVA: 0x001CFDDF File Offset: 0x001CDFDF
		public static MongoID operator ++(MongoID id)
		{
			return new MongoID(id, 1, false);
		}

		// Token: 0x06008406 RID: 33798 RVA: 0x001CFDE9 File Offset: 0x001CDFE9
		public static MongoID operator --(MongoID id)
		{
			return new MongoID(id, -1, false);
		}

		// Token: 0x06008407 RID: 33799 RVA: 0x001CFDF3 File Offset: 0x001CDFF3
		public static bool operator ==(MongoID a, MongoID b)
		{
			return a.Equals(b);
		}

		// Token: 0x06008408 RID: 33800 RVA: 0x001CFDFD File Offset: 0x001CDFFD
		public static bool operator !=(MongoID a, MongoID b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06008409 RID: 33801 RVA: 0x001CFE0A File Offset: 0x001CE00A
		public static bool operator >(MongoID a, MongoID b)
		{
			return a.TimeStamp > b.TimeStamp || (a.TimeStamp == b.TimeStamp && a.Counter > b.Counter);
		}

		// Token: 0x0600840A RID: 33802 RVA: 0x001CFE3A File Offset: 0x001CE03A
		public static bool operator <(MongoID a, MongoID b)
		{
			return a.TimeStamp < b.TimeStamp || (a.TimeStamp == b.TimeStamp && a.Counter < b.Counter);
		}

		// Token: 0x0600840B RID: 33803 RVA: 0x001CFE6A File Offset: 0x001CE06A
		public static bool operator >=(MongoID a, MongoID b)
		{
			return a == b || a > b;
		}

		// Token: 0x0600840C RID: 33804 RVA: 0x001CFE7E File Offset: 0x001CE07E
		public static bool operator <=(MongoID a, MongoID b)
		{
			return a == b || a < b;
		}

		// Token: 0x04006E68 RID: 28264
		[NonSerialized]
		public static System.Random Random = new System.Random();

		// Token: 0x04006E69 RID: 28265
		[NonSerialized]
		public static ulong ProcessId = MongoID.UInt64_0;

		// Token: 0x04006E6A RID: 28266
		[NonSerialized]
		public static uint NewIdCounter;

		// Token: 0x04006E6B RID: 28267
		[NonSerialized]
		public uint TimeStamp;

		// Token: 0x04006E6C RID: 28268
		[NonSerialized]
		public ulong Counter;

		// Token: 0x04006E6D RID: 28269
		[NonSerialized]
		public string StringID;
	}
}
