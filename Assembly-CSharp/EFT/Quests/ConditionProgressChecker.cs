using System;

namespace EFT.Quests
{
	// Token: 0x02002176 RID: 8566
	public class ConditionProgressChecker : IDisposable
	{
		// Token: 0x14000469 RID: 1129
		// (add) Token: 0x06010A4D RID: 68173 RVA: 0x0063704C File Offset: 0x0063524C
		// (remove) Token: 0x06010A4E RID: 68174 RVA: 0x00637084 File Offset: 0x00635284
		public event Action<ConditionProgressChecker> OnDisconnect;

		// Token: 0x1400046A RID: 1130
		// (add) Token: 0x06010A4F RID: 68175 RVA: 0x006370BC File Offset: 0x006352BC
		// (remove) Token: 0x06010A50 RID: 68176 RVA: 0x006370F4 File Offset: 0x006352F4
		public event Action<ConditionProgressChecker> OnConditionChanged;

		// Token: 0x1400046B RID: 1131
		// (add) Token: 0x06010A51 RID: 68177 RVA: 0x0063712C File Offset: 0x0063532C
		// (remove) Token: 0x06010A52 RID: 68178 RVA: 0x00637164 File Offset: 0x00635364
		public event Action<ConditionProgressChecker> OnReset;

		// Token: 0x06010A53 RID: 68179 RVA: 0x0022D201 File Offset: 0x0022B401
		public ConditionProgressChecker(Condition condition)
		{
			this.Condition = condition;
		}

		// Token: 0x06010A54 RID: 68180 RVA: 0x0063719C File Offset: 0x0063539C
		public virtual bool Test(object testValue)
		{
			double comparer = Convert.ToDouble(testValue);
			bool flag = this.Condition.compareMethod.Compare(comparer, (double)this.Condition.value);
			if (this.CurrentValue_1 == flag)
			{
				return flag;
			}
			this.CurrentValue_1 = flag;
			this.CallConditionChanged();
			return flag;
		}

		// Token: 0x06010A55 RID: 68181 RVA: 0x0022D210 File Offset: 0x0022B410
		public void CallConditionChanged()
		{
			Action<ConditionProgressChecker> onConditionChanged = this.OnConditionChanged;
			if (onConditionChanged == null)
			{
				return;
			}
			onConditionChanged(this);
		}

		// Token: 0x06010A56 RID: 68182 RVA: 0x0022D223 File Offset: 0x0022B423
		public void SetCurrentValueGetter(Func<ConditionProgressChecker, double> getter)
		{
			this.CurrentValueGetter = getter;
		}

		// Token: 0x17002C21 RID: 11297
		// (get) Token: 0x06010A57 RID: 68183 RVA: 0x0022D22C File Offset: 0x0022B42C
		public double CurrentValue
		{
			get
			{
				if (this.HasGetter())
				{
					return this.CurrentValueGetter(this);
				}
				return 0.0;
			}
		}

		// Token: 0x06010A58 RID: 68184 RVA: 0x0022D24C File Offset: 0x0022B44C
		public void Disconnect()
		{
			this.CurrentValueGetter = null;
			Action<ConditionProgressChecker> onDisconnect = this.OnDisconnect;
			if (onDisconnect != null)
			{
				onDisconnect(this);
			}
			this.OnDisconnect = null;
			this.OnReset = null;
		}

		// Token: 0x06010A59 RID: 68185 RVA: 0x0022D275 File Offset: 0x0022B475
		public void Reset()
		{
			Action<ConditionProgressChecker> onReset = this.OnReset;
			if (onReset == null)
			{
				return;
			}
			onReset(this);
		}

		// Token: 0x06010A5A RID: 68186 RVA: 0x0022D288 File Offset: 0x0022B488
		public bool Test()
		{
			return this.Test(this.CurrentValue);
		}

		// Token: 0x06010A5B RID: 68187 RVA: 0x0022D29B File Offset: 0x0022B49B
		public bool HasGetter()
		{
			return this.CurrentValueGetter != null;
		}

		// Token: 0x06010A5C RID: 68188 RVA: 0x006371E8 File Offset: 0x006353E8
		public override string ToString()
		{
			return string.Format("{0}:({1}) {2} {3} currentValue:{4} done:{5}", new object[]
			{
				this.Condition.GetType(),
				this.Condition.id,
				this.Condition.compareMethod,
				this.Condition.value,
				this.CurrentValue,
				this.Test()
			});
		}

		// Token: 0x06010A5D RID: 68189 RVA: 0x0022D2A6 File Offset: 0x0022B4A6
		public void Dispose()
		{
			this.Disconnect();
		}

		// Token: 0x0400CC64 RID: 52324
		public readonly Condition Condition;

		// Token: 0x0400CC65 RID: 52325
		[NonSerialized]
		public Func<ConditionProgressChecker, double> CurrentValueGetter;

		// Token: 0x0400CC66 RID: 52326
		[NonSerialized]
		public bool CurrentValue_1;
	}
}
