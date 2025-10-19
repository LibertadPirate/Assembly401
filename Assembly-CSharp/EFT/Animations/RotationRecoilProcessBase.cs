using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016D8 RID: 5848
	[Serializable]
	public class RotationRecoilProcessBase : RecoilProcessBase
	{
		// Token: 0x0400937F RID: 37759
		[Tooltip("Максимальный базовый угол разброса вращения оружия от отдачи, применяеться при подсчете базового угла отдачи во время инициализации оружия")]
		public int MaxRecoilRotationAngle = 90;
	}
}
