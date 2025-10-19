using System;
using System.Globalization;
using System.IO;

namespace AnimationEventSystem
{
	// Token: 0x02000D7D RID: 3453
	[Serializable]
	public class AnimationEventParameter : ICloneable, IAnimatorEventParameter
	{
		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x060069FB RID: 27131 RVA: 0x001BE93F File Offset: 0x001BCB3F
		public bool BoolParam
		{
			get
			{
				return this.BoolParam;
			}
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x060069FC RID: 27132 RVA: 0x001BE947 File Offset: 0x001BCB47
		public float FloatParam
		{
			get
			{
				return this.FloatParam;
			}
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x060069FD RID: 27133 RVA: 0x001BE94F File Offset: 0x001BCB4F
		public int IntParam
		{
			get
			{
				return this.IntParam;
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x060069FE RID: 27134 RVA: 0x001BE957 File Offset: 0x001BCB57
		public string StringParam
		{
			get
			{
				return this.StringParam;
			}
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x060069FF RID: 27135 RVA: 0x001BE95F File Offset: 0x001BCB5F
		public EAnimationEventParamType ParamType
		{
			get
			{
				return this.ParamType;
			}
		}

		// Token: 0x06006A00 RID: 27136 RVA: 0x0042CAE4 File Offset: 0x0042ACE4
		public object Clone()
		{
			return new AnimationEventParameter
			{
				BoolParam = this.BoolParam,
				FloatParam = this.FloatParam,
				IntParam = this.IntParam,
				StringParam = this.StringParam,
				ParamType = this.ParamType
			};
		}

		// Token: 0x06006A01 RID: 27137 RVA: 0x0042CB34 File Offset: 0x0042AD34
		public void Serialize(BinaryWriter writer)
		{
			writer.Write((short)this.ParamType);
			if (this.ParamType == EAnimationEventParamType.None)
			{
				return;
			}
			writer.Write(this.BoolParam);
			writer.Write(this.FloatParam);
			writer.Write(this.IntParam);
			writer.Write(this.StringParam);
		}

		// Token: 0x06006A02 RID: 27138 RVA: 0x0042CB88 File Offset: 0x0042AD88
		public void Deserialize(BinaryReader reader)
		{
			this.ParamType = (EAnimationEventParamType)reader.ReadInt16();
			if (this.ParamType == EAnimationEventParamType.None)
			{
				return;
			}
			this.BoolParam = reader.ReadBoolean();
			this.FloatParam = reader.ReadSingle();
			this.IntParam = reader.ReadInt32();
			this.StringParam = reader.ReadString();
		}

		// Token: 0x06006A03 RID: 27139 RVA: 0x0042CBDC File Offset: 0x0042ADDC
		public override string ToString()
		{
			switch (this.ParamType)
			{
			case EAnimationEventParamType.None:
				return "";
			case EAnimationEventParamType.Int32:
				return this.IntParam.ToString();
			case EAnimationEventParamType.Float:
				return this.FloatParam.ToString(CultureInfo.InvariantCulture);
			case EAnimationEventParamType.String:
				return this.StringParam;
			case EAnimationEventParamType.Boolean:
				return this.BoolParam.ToString();
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06006A04 RID: 27140 RVA: 0x0042CC48 File Offset: 0x0042AE48
		public object GetParameter()
		{
			switch (this.ParamType)
			{
			case EAnimationEventParamType.Int32:
				return this.IntParam;
			case EAnimationEventParamType.Float:
				return this.FloatParam;
			case EAnimationEventParamType.String:
				return this.StringParam;
			case EAnimationEventParamType.Boolean:
				return this.BoolParam;
			default:
				return null;
			}
		}

		// Token: 0x06006A05 RID: 27141 RVA: 0x0042CCA0 File Offset: 0x0042AEA0
		public string GetSelectedParameterFieldName()
		{
			switch (this.ParamType)
			{
			case EAnimationEventParamType.Int32:
				return "IntParam";
			case EAnimationEventParamType.Float:
				return "FloatParam";
			case EAnimationEventParamType.String:
				return "StringParam";
			case EAnimationEventParamType.Boolean:
				return "BoolParam";
			default:
				return "";
			}
		}

		// Token: 0x06006A06 RID: 27142 RVA: 0x001BE967 File Offset: 0x001BCB67
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((AnimationEventParameter)obj)));
		}

		// Token: 0x06006A07 RID: 27143 RVA: 0x0042CCEC File Offset: 0x0042AEEC
		public override int GetHashCode()
		{
			return (((this.BoolParam.GetHashCode() * 397 ^ this.FloatParam.GetHashCode()) * 397 ^ this.IntParam) * 397 ^ ((this.StringParam != null) ? this.StringParam.GetHashCode() : 0)) * 397 ^ (int)this.ParamType;
		}

		// Token: 0x06006A08 RID: 27144 RVA: 0x0042CD50 File Offset: 0x0042AF50
		public bool Equals(AnimationEventParameter other)
		{
			return this.BoolParam == other.BoolParam && this.FloatParam.Equals(other.FloatParam) && this.IntParam == other.IntParam && this.StringParam == other.StringParam && this.ParamType == other.ParamType;
		}

		// Token: 0x04005D50 RID: 23888
		public bool BoolParam;

		// Token: 0x04005D51 RID: 23889
		public float FloatParam;

		// Token: 0x04005D52 RID: 23890
		public int IntParam;

		// Token: 0x04005D53 RID: 23891
		public string StringParam;

		// Token: 0x04005D54 RID: 23892
		public EAnimationEventParamType ParamType;
	}
}
