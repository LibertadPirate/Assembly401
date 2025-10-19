using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace AnimationEventSystem
{
	// Token: 0x02000D7A RID: 3450
	[Serializable]
	public class AnimationEvent : ICloneable
	{
		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x060069EC RID: 27116 RVA: 0x001BE810 File Offset: 0x001BCA10
		// (set) Token: 0x060069ED RID: 27117 RVA: 0x001BE818 File Offset: 0x001BCA18
		public string FunctionName
		{
			get
			{
				return this._functionName;
			}
			set
			{
				this._functionName = value;
				this._functionNameHash = (string.IsNullOrEmpty(this._functionName) ? 0 : this._functionName.GetHashCode());
			}
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x060069EE RID: 27118 RVA: 0x001BE842 File Offset: 0x001BCA42
		public int FunctionNameHash
		{
			get
			{
				return this._functionNameHash;
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x060069EF RID: 27119 RVA: 0x001BE84A File Offset: 0x001BCA4A
		// (set) Token: 0x060069F0 RID: 27120 RVA: 0x001BE852 File Offset: 0x001BCA52
		public float Time
		{
			get
			{
				return this._time;
			}
			set
			{
				this._time = Mathf.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x060069F1 RID: 27121 RVA: 0x001BE86A File Offset: 0x001BCA6A
		public AnimationEvent()
		{
			this.Parameter = new AnimationEventParameter
			{
				ParamType = EAnimationEventParamType.None
			};
		}

		// Token: 0x060069F2 RID: 27122 RVA: 0x001BE88B File Offset: 0x001BCA8B
		public bool IsTimeToFire(float previousNormalizedTime, float normalizedTime)
		{
			return this._time >= previousNormalizedTime && this._time < normalizedTime;
		}

		// Token: 0x060069F3 RID: 27123 RVA: 0x0042C838 File Offset: 0x0042AA38
		public bool IsConditionsSucceed(IAnimator animator)
		{
			if (!this.Enabled)
			{
				return false;
			}
			if (this.EventConditions == null)
			{
				return true;
			}
			for (int i = 0; i < this.EventConditions.Count; i++)
			{
				if (!this.EventConditions[i].IsSucceed(animator))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060069F4 RID: 27124 RVA: 0x0042C888 File Offset: 0x0042AA88
		public object Clone()
		{
			AnimationEvent animationEvent = new AnimationEvent
			{
				Parameter = (AnimationEventParameter)this.Parameter.Clone(),
				Enabled = this.Enabled,
				_functionName = this._functionName,
				_functionNameHash = this._functionNameHash,
				_time = this._time
			};
			if (this.EventConditions != null)
			{
				animationEvent.EventConditions = new List<EventCondition>();
				for (int i = 0; i < this.EventConditions.Count; i++)
				{
					animationEvent.EventConditions.Add((EventCondition)this.EventConditions[i].Clone());
				}
			}
			return animationEvent;
		}

		// Token: 0x060069F5 RID: 27125 RVA: 0x0042C92C File Offset: 0x0042AB2C
		public void Serialize(BinaryWriter writer)
		{
			this.Parameter.Serialize(writer);
			writer.Write(this.Enabled);
			writer.Write(this._functionName);
			writer.Write(this._functionNameHash);
			writer.Write(this._time);
			if (this.EventConditions == null)
			{
				writer.Write(0);
				return;
			}
			writer.Write((short)this.EventConditions.Count);
			for (int i = 0; i < this.EventConditions.Count; i++)
			{
				this.EventConditions[i].Serialize(writer);
			}
		}

		// Token: 0x060069F6 RID: 27126 RVA: 0x0042C9C0 File Offset: 0x0042ABC0
		public void Deserialize(BinaryReader reader)
		{
			this.Parameter.Deserialize(reader);
			this.Enabled = reader.ReadBoolean();
			this._functionName = reader.ReadString();
			this._functionNameHash = reader.ReadInt32();
			this._time = reader.ReadSingle();
			short num = reader.ReadInt16();
			if (num == 0)
			{
				this.EventConditions = null;
				return;
			}
			this.EventConditions = new List<EventCondition>((int)num);
			for (int i = 0; i < (int)num; i++)
			{
				EventCondition eventCondition = new EventCondition();
				eventCondition.Deserialize(reader);
				this.EventConditions.Add(eventCondition);
			}
		}

		// Token: 0x060069F7 RID: 27127 RVA: 0x001BE8A1 File Offset: 0x001BCAA1
		public override string ToString()
		{
			return string.Format("{0}({1}) : {2} | {3}", new object[]
			{
				this.FunctionName,
				this.Parameter,
				this.Time,
				this.FunctionNameHash
			});
		}

		// Token: 0x060069F8 RID: 27128 RVA: 0x001BE8E1 File Offset: 0x001BCAE1
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((AnimationEvent)obj)));
		}

		// Token: 0x060069F9 RID: 27129 RVA: 0x0042CA4C File Offset: 0x0042AC4C
		public bool Equals(AnimationEvent other)
		{
			return this.EventConditions == null == (other.EventConditions == null) && (this.EventConditions == null || this.EventConditions.SequenceEqual(other.EventConditions)) && (object.Equals(this.Parameter, other.Parameter) && this._functionName == other._functionName && this._functionNameHash == other._functionNameHash && this.Enabled == other.Enabled) && this._time.Equals(other._time);
		}

		// Token: 0x04005D43 RID: 23875
		public const float MAX_EVENT_TIME = 1f;

		// Token: 0x04005D44 RID: 23876
		public AnimationEventParameter Parameter;

		// Token: 0x04005D45 RID: 23877
		[SerializeField]
		public string _functionName;

		// Token: 0x04005D46 RID: 23878
		[SerializeField]
		public int _functionNameHash;

		// Token: 0x04005D47 RID: 23879
		public bool Enabled = true;

		// Token: 0x04005D48 RID: 23880
		[SerializeField]
		public float _time;

		// Token: 0x04005D49 RID: 23881
		public List<EventCondition> EventConditions;
	}
}
