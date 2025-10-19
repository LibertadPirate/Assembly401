using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace EFT.Hideout
{
	// Token: 0x02001396 RID: 5014
	public class InteractiveAmbianceObject<T> : AmbianceObject<T>, GInterface243
	{
		// Token: 0x17001790 RID: 6032
		// (get) Token: 0x0600A028 RID: 41000 RVA: 0x001E27D1 File Offset: 0x001E09D1
		// (set) Token: 0x0600A029 RID: 41001 RVA: 0x001E27D9 File Offset: 0x001E09D9
		public ELightStatus PreviousStatus { get; set; }

		// Token: 0x17001791 RID: 6033
		// (get) Token: 0x0600A02A RID: 41002 RVA: 0x001E27E2 File Offset: 0x001E09E2
		// (set) Token: 0x0600A02B RID: 41003 RVA: 0x001E27EA File Offset: 0x001E09EA
		public ELightStatus CurrentStatus { get; set; }

		// Token: 0x17001792 RID: 6034
		// (get) Token: 0x0600A02C RID: 41004 RVA: 0x004E1168 File Offset: 0x004DF368
		public ELightStatus CombinedStatus
		{
			get
			{
				if (this.bool_1)
				{
					this.Active = base.gameObject.activeInHierarchy;
					this.bool_1 = false;
				}
				if (this.Enabled && this.Active)
				{
					return this.CurrentStatus;
				}
				if (this.CurrentStatus == ELightStatus.None)
				{
					return ELightStatus.None;
				}
				return ELightStatus.OutOfFuel;
			}
		}

		// Token: 0x17001793 RID: 6035
		// (get) Token: 0x0600A02D RID: 41005 RVA: 0x001E27F3 File Offset: 0x001E09F3
		// (set) Token: 0x0600A02E RID: 41006 RVA: 0x001E27FB File Offset: 0x001E09FB
		public bool Enabled { get; set; } = true;

		// Token: 0x17001794 RID: 6036
		// (get) Token: 0x0600A02F RID: 41007 RVA: 0x001E2804 File Offset: 0x001E0A04
		// (set) Token: 0x0600A030 RID: 41008 RVA: 0x001E280C File Offset: 0x001E0A0C
		public bool Active { get; set; }

		// Token: 0x0600A031 RID: 41009 RVA: 0x001E2815 File Offset: 0x001E0A15
		public void SetEnable(bool value)
		{
			if (this.Enabled == value)
			{
				return;
			}
			this.Enabled = value;
			this.bool_0 = true;
			this.Interact();
			this.bool_0 = false;
		}

		// Token: 0x0600A032 RID: 41010 RVA: 0x001E283C File Offset: 0x001E0A3C
		public virtual void OnEnable()
		{
			this.Active = true;
			this.Interact();
		}

		// Token: 0x0600A033 RID: 41011 RVA: 0x001E284B File Offset: 0x001E0A4B
		public virtual void OnDisable()
		{
			this.Active = false;
			this.Interact();
		}

		// Token: 0x0600A034 RID: 41012 RVA: 0x004E11B8 File Offset: 0x004DF3B8
		public void Interact()
		{
			InteractiveAmbianceObject<T>.Struct606 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.interactiveAmbianceObject_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<InteractiveAmbianceObject<T>.Struct606>(ref @struct);
		}

		// Token: 0x0600A035 RID: 41013 RVA: 0x004E11F0 File Offset: 0x004DF3F0
		public override Task<bool> PerformInteraction(ELightStatus status)
		{
			InteractiveAmbianceObject<T>.Struct607 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.interactiveAmbianceObject_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<InteractiveAmbianceObject<T>.Struct607>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A037 RID: 41015 RVA: 0x001E2870 File Offset: 0x001E0A70
		[CompilerGenerated]
		[DebuggerHidden]
		public Task<bool> method_0(ELightStatus status)
		{
			return base.PerformInteraction(status);
		}

		// Token: 0x040082DA RID: 33498
		private bool bool_0;

		// Token: 0x040082DB RID: 33499
		private bool bool_1 = true;

		// Token: 0x040082DC RID: 33500
		[CompilerGenerated]
		private ELightStatus elightStatus_0;

		// Token: 0x040082DD RID: 33501
		[CompilerGenerated]
		private ELightStatus elightStatus_1;

		// Token: 0x040082DE RID: 33502
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x040082DF RID: 33503
		[CompilerGenerated]
		private bool bool_3;
	}
}
