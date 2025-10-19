using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Hideout.ShootingRange
{
	// Token: 0x02001486 RID: 5254
	public class PaperTargetControl : InteractiveShootingRange
	{
		// Token: 0x0600A852 RID: 43090 RVA: 0x004F8F88 File Offset: 0x004F7188
		public override ActionsReturnClass InteractionStates(HideoutPlayerOwner owner)
		{
			ActionsReturnClass actionsReturnClass = base.InteractionStates(owner);
			actionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "hideout/Replace targets",
				Action = new Action(this.method_1)
			});
			actionsReturnClass.SelectAction(actionsReturnClass.Actions[0]);
			return actionsReturnClass;
		}

		// Token: 0x0600A853 RID: 43091 RVA: 0x004F8FDC File Offset: 0x004F71DC
		public void method_1()
		{
			this._replaceTargetsAudio.Play();
			PaperTarget[] paperTargets = this._paperTargets;
			for (int i = 0; i < paperTargets.Length; i++)
			{
				paperTargets[i].Replace();
			}
		}

		// Token: 0x0600A854 RID: 43092 RVA: 0x001E7FFF File Offset: 0x001E61FF
		public void method_2()
		{
			this._paperTargets = Resources.FindObjectsOfTypeAll<PaperTarget>().Where(new Func<PaperTarget, bool>(PaperTargetControl.Class2022.class2022_0.method_0)).ToArray<PaperTarget>();
		}

		// Token: 0x04008832 RID: 34866
		[Space]
		[SerializeField]
		private PaperTarget[] _paperTargets;

		// Token: 0x04008833 RID: 34867
		[Space]
		[SerializeField]
		private AudioSource _replaceTargetsAudio;

		// Token: 0x02002E31 RID: 11825
		[CompilerGenerated]
		[Serializable]
		public class Class2022
		{
			// Token: 0x060135DB RID: 79323 RVA: 0x0024A5AD File Offset: 0x002487AD
			public bool method_0(PaperTarget v)
			{
				return v.gameObject.activeInHierarchy;
			}

			// Token: 0x040100B6 RID: 65718
			public static readonly PaperTargetControl.Class2022 class2022_0 = new PaperTargetControl.Class2022();

			// Token: 0x040100B7 RID: 65719
			public static Func<PaperTarget, bool> func_0;
		}
	}
}
