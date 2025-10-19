using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using JetBrains.Annotations;

namespace EFT.InventoryLogic
{
	// Token: 0x020018C6 RID: 6342
	public class FaceShieldComponent : GClass3379
	{
		// Token: 0x17001FC5 RID: 8133
		// (get) Token: 0x0600C631 RID: 50737 RVA: 0x001FADF2 File Offset: 0x001F8FF2
		// (set) Token: 0x0600C632 RID: 50738 RVA: 0x001FADFA File Offset: 0x001F8FFA
		[GAttribute25]
		public byte Hits
		{
			get
			{
				return this.Hits_1;
			}
			set
			{
				if (this.Hits_1 == value)
				{
					return;
				}
				this.Hits_1 = value;
				this.HitsChanged.Invoke();
			}
		}

		// Token: 0x17001FC6 RID: 8134
		// (get) Token: 0x0600C633 RID: 50739 RVA: 0x001FAE18 File Offset: 0x001F9018
		public FaceShieldComponent.EMask Mask
		{
			get
			{
				return this.Template.Mask;
			}
		}

		// Token: 0x17001FC7 RID: 8135
		// (get) Token: 0x0600C634 RID: 50740 RVA: 0x001FAE25 File Offset: 0x001F9025
		public float BlindnessProtection
		{
			get
			{
				return this.Template.BlindnessProtection;
			}
		}

		// Token: 0x0600C635 RID: 50741 RVA: 0x001FAE32 File Offset: 0x001F9032
		public void StoreValidationTimestamp()
		{
		}

		// Token: 0x0600C636 RID: 50742 RVA: 0x001FAE34 File Offset: 0x001F9034
		public bool TimestampIsValid(int frameCount)
		{
			return true;
		}

		// Token: 0x0600C637 RID: 50743 RVA: 0x0054E77C File Offset: 0x0054C97C
		public FaceShieldComponent(Item item, [CanBeNull] TogglableComponent togglable, GInterface387 template) : base(item)
		{
			this.Template = template;
			this.Togglable = togglable;
			GClass3378 gclass = new GClass3378(EItemAttributeId.BlindnessProtection);
			gclass.Name = EItemAttributeId.BlindnessProtection.GetName();
			gclass.Base = new Func<float>(this.method_0);
			gclass.StringValue = new Func<string>(this.method_1);
			gclass.DisplayType = new Func<EItemAttributeDisplayType>(FaceShieldComponent.Class2291.class2291_0.method_0);
			item.AddOrReplaceAttribute(gclass, true);
			if (this.HitSeed == 0)
			{
				this.HitSeed = (byte)(EFTDateTimeClass.Now.Ticks & 255L);
			}
		}

		// Token: 0x0600C638 RID: 50744 RVA: 0x001FAE37 File Offset: 0x001F9037
		[CompilerGenerated]
		public float method_0()
		{
			return this.Template.BlindnessProtection;
		}

		// Token: 0x0600C639 RID: 50745 RVA: 0x001FAE44 File Offset: 0x001F9044
		[CompilerGenerated]
		public string method_1()
		{
			return string.Format("{0:P0}", this.Template.BlindnessProtection);
		}

		// Token: 0x04009C07 RID: 39943
		[CanBeNull]
		public readonly TogglableComponent Togglable;

		// Token: 0x04009C08 RID: 39944
		[GAttribute25]
		public byte HitSeed;

		// Token: 0x04009C09 RID: 39945
		[NonSerialized]
		public readonly BindableEvent HitsChanged = new BindableEvent();

		// Token: 0x04009C0A RID: 39946
		[NonSerialized]
		public GInterface387 Template;

		// Token: 0x04009C0B RID: 39947
		[NonSerialized]
		public byte Hits_1;

		// Token: 0x020030E1 RID: 12513
		public enum EMask
		{
			// Token: 0x04010969 RID: 67945
			NoMask,
			// Token: 0x0401096A RID: 67946
			Narrow,
			// Token: 0x0401096B RID: 67947
			Wide
		}

		// Token: 0x020030E2 RID: 12514
		[CompilerGenerated]
		[Serializable]
		public class Class2291
		{
			// Token: 0x06013E1E RID: 81438 RVA: 0x0024FE78 File Offset: 0x0024E078
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0401096C RID: 67948
			public static readonly FaceShieldComponent.Class2291 class2291_0 = new FaceShieldComponent.Class2291();

			// Token: 0x0401096D RID: 67949
			public static Func<EItemAttributeDisplayType> func_0;
		}
	}
}
