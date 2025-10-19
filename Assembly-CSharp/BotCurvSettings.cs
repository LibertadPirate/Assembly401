using System;
using UnityEngine;

// Token: 0x020004B1 RID: 1201
public class BotCurvSettings : ScriptableObject
{
	// Token: 0x17000702 RID: 1794
	// (get) Token: 0x060028AA RID: 10410 RVA: 0x00191CF0 File Offset: 0x0018FEF0
	public static BotCurvSettings Instance
	{
		get
		{
			BotCurvSettings result;
			if ((result = BotCurvSettings.botCurvSettings_0) == null)
			{
				result = (BotCurvSettings.botCurvSettings_0 = GClass861.Load<BotCurvSettings>("botCurvSettings"));
			}
			return result;
		}
	}

	// Token: 0x060028AB RID: 10411 RVA: 0x00191D0B File Offset: 0x0018FF0B
	public BotCurvSettings Copy()
	{
		return UnityEngine.Object.Instantiate<BotCurvSettings>(this);
	}

	// Token: 0x04001C56 RID: 7254
	private static BotCurvSettings botCurvSettings_0;

	// Token: 0x04001C57 RID: 7255
	public AnimationCurve NightVisionSettings;

	// Token: 0x04001C58 RID: 7256
	public AnimationCurve StandartVisionSettings;

	// Token: 0x04001C59 RID: 7257
	public AnimationCurve VisionAngCoef;

	// Token: 0x04001C5A RID: 7258
	public AnimationCurve AimTime2Dist;

	// Token: 0x04001C5B RID: 7259
	public AnimationCurve AimAngCoef;

	// Token: 0x04001C5C RID: 7260
	public AnimationCurve AgsAimUp;

	// Token: 0x04001C5D RID: 7261
	public AnimationCurve MoveStartCurv;
}
