using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Bsg.GameSettings
{
	// Token: 0x02000A29 RID: 2601
	[Serializable]
	public class ListGameSetting<TType> : GameSetting<List<TType>>
	{
		// Token: 0x06005467 RID: 21607 RVA: 0x003DAA54 File Offset: 0x003D8C54
		public ListGameSetting(string key, ListGameSetting<TType>.GDelegate37 copyItem = null, ListGameSetting<TType>.GDelegate36 equalityCheck = null, Func<List<TType>, List<TType>> preProcessor = null) : base(key, preProcessor)
		{
			this.Value = new List<TType>();
			ListGameSetting<TType>.GDelegate37 copyItem2 = copyItem;
			if (copyItem == null && (copyItem2 = ListGameSetting<TType>.Class772.gdelegate37_0) == null)
			{
				copyItem2 = (ListGameSetting<TType>.Class772.gdelegate37_0 = new ListGameSetting<TType>.GDelegate37(ListGameSetting<TType>.Class772.class772_0.method_0));
			}
			this.CopyItem = copyItem2;
			this.EqualityCheck = (equalityCheck ?? new ListGameSetting<TType>.GDelegate36(EqualityComparer<TType>.Default.Equals));
		}

		// Token: 0x06005468 RID: 21608 RVA: 0x001B073D File Offset: 0x001AE93D
		public override List<TType> GetValue()
		{
			return this.Value;
		}

		// Token: 0x06005469 RID: 21609 RVA: 0x003DAAC8 File Offset: 0x003D8CC8
		public override Task SetValue(List<TType> value)
		{
			ListGameSetting<TType>.Struct194 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.listGameSetting_0 = this;
			@struct.value = value;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ListGameSetting<TType>.Struct194>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600546A RID: 21610 RVA: 0x003DAB14 File Offset: 0x003D8D14
		public override bool HasSameValue(GameSetting<List<TType>> other)
		{
			List<TType> value = other.Value;
			bool flag = base.Value == null;
			bool flag2 = value == null;
			if (flag || flag2)
			{
				return flag == flag2;
			}
			if (base.Value.Count != value.Count)
			{
				return false;
			}
			for (int i = 0; i < base.Value.Count; i++)
			{
				if (!this.EqualityCheck(base.Value[i], value[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600546B RID: 21611 RVA: 0x003DAB90 File Offset: 0x003D8D90
		public override void TakeValueFrom(GameSetting<List<TType>> other)
		{
			base.Value.Clear();
			if (other.Value != null)
			{
				foreach (TType item in other.Value)
				{
					base.Value.Add(this.CopyItem(item));
				}
			}
			this.ForceApply();
		}

		// Token: 0x0600546C RID: 21612 RVA: 0x001B0745 File Offset: 0x001AE945
		public override Action Bind(Action<List<TType>> handler)
		{
			return this.OnListChanged.Bind(handler, base.Value);
		}

		// Token: 0x0600546D RID: 21613 RVA: 0x001B0759 File Offset: 0x001AE959
		public override Action Subscribe(Action<List<TType>> handler)
		{
			return this.OnListChanged.Subscribe(handler);
		}

		// Token: 0x0600546E RID: 21614 RVA: 0x001B0767 File Offset: 0x001AE967
		public override Action BindWithoutValue(IHandler handler)
		{
			throw new Exception("ListGameSetting does not support BindWithoutValue");
		}

		// Token: 0x0600546F RID: 21615 RVA: 0x001B0773 File Offset: 0x001AE973
		public override void ResetToDefault()
		{
			base.Value.Clear();
			this.ForceApply();
		}

		// Token: 0x06005470 RID: 21616 RVA: 0x001B0786 File Offset: 0x001AE986
		public override void ForceApply()
		{
			this.OnListChanged.Invoke(base.Value);
		}

		// Token: 0x06005471 RID: 21617 RVA: 0x001B0799 File Offset: 0x001AE999
		public TType[] ToArray()
		{
			return base.Value.ToArray();
		}

		// Token: 0x04004AA5 RID: 19109
		[NonSerialized]
		public OnEventClass<List<TType>> OnListChanged = new OnEventClass<List<TType>>();

		// Token: 0x04004AA6 RID: 19110
		[NonSerialized]
		public ListGameSetting<TType>.GDelegate36 EqualityCheck;

		// Token: 0x04004AA7 RID: 19111
		[NonSerialized]
		public ListGameSetting<TType>.GDelegate37 CopyItem;

		// Token: 0x04004AA8 RID: 19112
		[NonSerialized]
		public new List<TType> Value;

		// Token: 0x02002672 RID: 9842
		// (Invoke) Token: 0x060119A6 RID: 72102
		public delegate bool GDelegate36(T x, T y);

		// Token: 0x02002673 RID: 9843
		// (Invoke) Token: 0x060119AA RID: 72106
		public delegate T GDelegate37(T item);

		// Token: 0x02002674 RID: 9844
		[CompilerGenerated]
		[Serializable]
		public class Class772
		{
			// Token: 0x060119AF RID: 72111 RVA: 0x00237337 File Offset: 0x00235537
			public TType method_0(TType item)
			{
				return item;
			}

			// Token: 0x0400E0B9 RID: 57529
			public static readonly ListGameSetting<TType>.Class772 class772_0 = new ListGameSetting<TType>.Class772();

			// Token: 0x0400E0BA RID: 57530
			public static ListGameSetting<TType>.GDelegate37 gdelegate37_0;
		}
	}
}
