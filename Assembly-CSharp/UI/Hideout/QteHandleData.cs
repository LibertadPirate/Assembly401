using System;
using System.Collections.Generic;
using EFT;
using EFT.Hideout;
using UnityEngine;

namespace UI.Hideout
{
	// Token: 0x020009DD RID: 2525
	[Serializable]
	public class QteHandleData : QteData
	{
		// Token: 0x060052A2 RID: 21154 RVA: 0x001AF139 File Offset: 0x001AD339
		public QteHandleData(QteData backendData)
		{
			base.Update(backendData);
		}

		// Token: 0x04004913 RID: 18707
		[SerializeField]
		public Vector3 PlayerPosition;

		// Token: 0x04004914 RID: 18708
		[SerializeField]
		public Vector3 PlayerRotation;

		// Token: 0x04004915 RID: 18709
		[Space(10f)]
		[SerializeField]
		public List<QteHandleData.PropsData> Props = new List<QteHandleData.PropsData>();

		// Token: 0x04004916 RID: 18710
		[Space(10f)]
		[SerializeField]
		public RuntimeAnimatorController HideoutAnimatorController;

		// Token: 0x04004917 RID: 18711
		[Space(10f)]
		public Dictionary<string, SoundBank> Sounds = new Dictionary<string, SoundBank>();

		// Token: 0x02002633 RID: 9779
		public enum EPropsTarget
		{
			// Token: 0x0400DFAF RID: 57263
			LeftPalm,
			// Token: 0x0400DFB0 RID: 57264
			RightPalm
		}

		// Token: 0x02002634 RID: 9780
		[Serializable]
		public class PropsVariantData : QteHandleData.PropsData
		{
			// Token: 0x0400DFB1 RID: 57265
			public int Trigger;
		}

		// Token: 0x02002635 RID: 9781
		[Serializable]
		public class PropsData
		{
			// Token: 0x0400DFB2 RID: 57266
			public QteHandleData.EPropsTarget Target;

			// Token: 0x0400DFB3 RID: 57267
			public GameObject Prefab;

			// Token: 0x0400DFB4 RID: 57268
			public Vector3 Position;

			// Token: 0x0400DFB5 RID: 57269
			public Vector3 Rotation;
		}
	}
}
