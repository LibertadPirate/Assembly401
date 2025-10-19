using System;
using System.IO;

namespace AnimationEventSystem
{
	// Token: 0x02000D88 RID: 3464
	[Serializable]
	public class EventCondition : ICloneable
	{
		// Token: 0x06006A44 RID: 27204 RVA: 0x0042D380 File Offset: 0x0042B580
		static EventCondition()
		{
			EventCondition.CONDITION_DELEGATES[0] = new EventCondition.Delegate4(EventCondition.smethod_8);
			EventCondition.CONDITION_DELEGATES[1] = new EventCondition.Delegate4(EventCondition.smethod_7);
			EventCondition.CONDITION_DELEGATES[2] = new EventCondition.Delegate4(EventCondition.smethod_6);
			EventCondition.CONDITION_DELEGATES[3] = new EventCondition.Delegate4(EventCondition.smethod_5);
			EventCondition.CONDITION_DELEGATES[4] = new EventCondition.Delegate4(EventCondition.smethod_4);
			EventCondition.CONDITION_DELEGATES[5] = new EventCondition.Delegate4(EventCondition.smethod_3);
			EventCondition.CONDITION_DELEGATES[6] = new EventCondition.Delegate4(EventCondition.smethod_2);
			EventCondition.CONDITION_DELEGATES[7] = new EventCondition.Delegate4(EventCondition.smethod_1);
			EventCondition.CONDITION_DELEGATES[8] = new EventCondition.Delegate4(EventCondition.smethod_0);
		}

		// Token: 0x06006A45 RID: 27205 RVA: 0x001BED05 File Offset: 0x001BCF05
		public static bool smethod_0(EventCondition condition, IAnimator animator)
		{
			return animator.GetBool(condition.CachedNameHash) == condition.BoolValue;
		}

		// Token: 0x06006A46 RID: 27206 RVA: 0x001BED1B File Offset: 0x001BCF1B
		public static bool smethod_1(EventCondition condition, IAnimator animator)
		{
			return animator.GetFloat(condition.CachedNameHash) < condition.FloatValue;
		}

		// Token: 0x06006A47 RID: 27207 RVA: 0x001BED31 File Offset: 0x001BCF31
		public static bool smethod_2(EventCondition condition, IAnimator animator)
		{
			return animator.GetFloat(condition.CachedNameHash) > condition.FloatValue;
		}

		// Token: 0x06006A48 RID: 27208 RVA: 0x001BED47 File Offset: 0x001BCF47
		public static bool smethod_3(EventCondition condition, IAnimator animator)
		{
			return animator.GetInteger(condition.CachedNameHash) <= condition.IntValue;
		}

		// Token: 0x06006A49 RID: 27209 RVA: 0x001BED60 File Offset: 0x001BCF60
		public static bool smethod_4(EventCondition condition, IAnimator animator)
		{
			return animator.GetInteger(condition.CachedNameHash) >= condition.IntValue;
		}

		// Token: 0x06006A4A RID: 27210 RVA: 0x001BED79 File Offset: 0x001BCF79
		public static bool smethod_5(EventCondition condition, IAnimator animator)
		{
			return animator.GetInteger(condition.CachedNameHash) < condition.IntValue;
		}

		// Token: 0x06006A4B RID: 27211 RVA: 0x001BED8F File Offset: 0x001BCF8F
		public static bool smethod_6(EventCondition condition, IAnimator animator)
		{
			return animator.GetInteger(condition.CachedNameHash) > condition.IntValue;
		}

		// Token: 0x06006A4C RID: 27212 RVA: 0x001BEDA5 File Offset: 0x001BCFA5
		public static bool smethod_7(EventCondition condition, IAnimator animator)
		{
			return animator.GetInteger(condition.CachedNameHash) != condition.IntValue;
		}

		// Token: 0x06006A4D RID: 27213 RVA: 0x001BEDBE File Offset: 0x001BCFBE
		public static bool smethod_8(EventCondition condition, IAnimator animator)
		{
			return animator.GetInteger(condition.CachedNameHash) == condition.IntValue;
		}

		// Token: 0x06006A4E RID: 27214 RVA: 0x001BEDD4 File Offset: 0x001BCFD4
		public bool IsSucceed(IAnimator animator)
		{
			if (this.ConditionMode_1 == EventCondition.EConditionType.None)
			{
				this.CachedNameHash = animator.StringToHash(this.ParameterName);
				this.method_0();
			}
			return EventCondition.CONDITION_DELEGATES[(int)this.ConditionMode_1](this, animator);
		}

		// Token: 0x06006A4F RID: 27215 RVA: 0x001BEE0A File Offset: 0x001BD00A
		public string ToString(IAnimator animator)
		{
			return string.Format("{0} {1}: {2}", this.ParameterName, this.ConditionMode, this.IsSucceed(animator));
		}

		// Token: 0x06006A50 RID: 27216 RVA: 0x0042D444 File Offset: 0x0042B644
		public void method_0()
		{
			switch (this.ConditionParamType)
			{
			case EEventConditionParamTypes.Int:
				switch (this.ConditionMode)
				{
				case EEventConditionModes.Equal:
					this.ConditionMode_1 = EventCondition.EConditionType.IntEqual;
					return;
				case EEventConditionModes.NotEqual:
					this.ConditionMode_1 = EventCondition.EConditionType.IntNotEqual;
					return;
				case EEventConditionModes.GreaterThan:
					this.ConditionMode_1 = EventCondition.EConditionType.IntGreaterThan;
					return;
				case EEventConditionModes.LessThan:
					this.ConditionMode_1 = EventCondition.EConditionType.IntLessThan;
					return;
				case EEventConditionModes.GreaterEqualThan:
					this.ConditionMode_1 = EventCondition.EConditionType.IntGreaterEqualThan;
					return;
				case EEventConditionModes.LessEqualThan:
					this.ConditionMode_1 = EventCondition.EConditionType.IntLessEqualThan;
					return;
				default:
					return;
				}
				break;
			case EEventConditionParamTypes.Float:
			{
				EEventConditionModes conditionMode = this.ConditionMode;
				if (conditionMode == EEventConditionModes.GreaterThan)
				{
					this.ConditionMode_1 = EventCondition.EConditionType.FloatGreaterThan;
					return;
				}
				if (conditionMode != EEventConditionModes.LessThan)
				{
					return;
				}
				this.ConditionMode_1 = EventCondition.EConditionType.FloatLessThan;
				return;
			}
			case EEventConditionParamTypes.Boolean:
				this.ConditionMode_1 = EventCondition.EConditionType.BoolEqual;
				return;
			default:
				return;
			}
		}

		// Token: 0x06006A51 RID: 27217 RVA: 0x0042D4E8 File Offset: 0x0042B6E8
		public object Clone()
		{
			return new EventCondition
			{
				BoolValue = this.BoolValue,
				FloatValue = this.FloatValue,
				IntValue = this.IntValue,
				ConditionMode_1 = this.ConditionMode_1,
				CachedNameHash = this.CachedNameHash,
				ConditionMode = this.ConditionMode,
				ConditionParamType = this.ConditionParamType,
				ParameterName = this.ParameterName
			};
		}

		// Token: 0x06006A52 RID: 27218 RVA: 0x0042D55C File Offset: 0x0042B75C
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.BoolValue);
			writer.Write(this.FloatValue);
			writer.Write(this.IntValue);
			writer.Write((short)this.ConditionMode_1);
			writer.Write(this.CachedNameHash);
			writer.Write((short)this.ConditionMode);
			writer.Write((short)this.ConditionParamType);
			writer.Write(this.ParameterName);
		}

		// Token: 0x06006A53 RID: 27219 RVA: 0x0042D5CC File Offset: 0x0042B7CC
		public void Deserialize(BinaryReader reader)
		{
			this.BoolValue = reader.ReadBoolean();
			this.FloatValue = reader.ReadSingle();
			this.IntValue = reader.ReadInt32();
			this.ConditionMode_1 = (EventCondition.EConditionType)reader.ReadInt16();
			this.CachedNameHash = reader.ReadInt32();
			this.ConditionMode = (EEventConditionModes)reader.ReadInt16();
			this.ConditionParamType = (EEventConditionParamTypes)reader.ReadInt16();
			this.ParameterName = reader.ReadString();
		}

		// Token: 0x06006A54 RID: 27220 RVA: 0x001BEE33 File Offset: 0x001BD033
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((EventCondition)obj)));
		}

		// Token: 0x06006A55 RID: 27221 RVA: 0x0042D63C File Offset: 0x0042B83C
		public override int GetHashCode()
		{
			return (((((this.BoolValue.GetHashCode() * 397 ^ this.FloatValue.GetHashCode()) * 397 ^ this.IntValue) * 397 ^ ((this.ParameterName != null) ? this.ParameterName.GetHashCode() : 0)) * 397 ^ this.CachedNameHash) * 397 ^ (int)this.ConditionMode_1) * 397 ^ (int)this.ConditionParamType;
		}

		// Token: 0x06006A56 RID: 27222 RVA: 0x0042D6B8 File Offset: 0x0042B8B8
		public bool Equals(EventCondition other)
		{
			return this.BoolValue == other.BoolValue && this.FloatValue.Equals(other.FloatValue) && this.IntValue == other.IntValue && this.ParameterName == other.ParameterName && this.CachedNameHash == other.CachedNameHash && this.ConditionMode_1 == other.ConditionMode_1 && this.ConditionParamType == other.ConditionParamType && this.ConditionMode == other.ConditionMode;
		}

		// Token: 0x04005D73 RID: 23923
		[NonSerialized]
		public static EventCondition.Delegate4[] CONDITION_DELEGATES = new EventCondition.Delegate4[9];

		// Token: 0x04005D74 RID: 23924
		public bool BoolValue;

		// Token: 0x04005D75 RID: 23925
		public float FloatValue;

		// Token: 0x04005D76 RID: 23926
		public int IntValue;

		// Token: 0x04005D77 RID: 23927
		public string ParameterName;

		// Token: 0x04005D78 RID: 23928
		[NonSerialized]
		public int CachedNameHash;

		// Token: 0x04005D79 RID: 23929
		[NonSerialized]
		public EventCondition.EConditionType ConditionMode_1 = EventCondition.EConditionType.None;

		// Token: 0x04005D7A RID: 23930
		public EEventConditionParamTypes ConditionParamType;

		// Token: 0x04005D7B RID: 23931
		public EEventConditionModes ConditionMode;

		// Token: 0x0200278F RID: 10127
		// (Invoke) Token: 0x06011CCF RID: 72911
		public delegate bool Delegate4(EventCondition condition, IAnimator animator);

		// Token: 0x02002790 RID: 10128
		public enum EConditionType
		{
			// Token: 0x0400E59D RID: 58781
			None = -1,
			// Token: 0x0400E59E RID: 58782
			IntEqual,
			// Token: 0x0400E59F RID: 58783
			IntNotEqual,
			// Token: 0x0400E5A0 RID: 58784
			IntGreaterThan,
			// Token: 0x0400E5A1 RID: 58785
			IntLessThan,
			// Token: 0x0400E5A2 RID: 58786
			IntGreaterEqualThan,
			// Token: 0x0400E5A3 RID: 58787
			IntLessEqualThan,
			// Token: 0x0400E5A4 RID: 58788
			FloatGreaterThan,
			// Token: 0x0400E5A5 RID: 58789
			FloatLessThan,
			// Token: 0x0400E5A6 RID: 58790
			BoolEqual,
			// Token: 0x0400E5A7 RID: 58791
			EConditionTypeEnumsCount
		}
	}
}
