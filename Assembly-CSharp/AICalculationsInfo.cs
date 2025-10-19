using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020004E0 RID: 1248
public class AICalculationsInfo : MonoBehaviour
{
	// Token: 0x06002980 RID: 10624 RVA: 0x0031CE4C File Offset: 0x0031B04C
	public void Save(BaseAICalcSystemInfo system)
	{
		foreach (BaseAICalcSystemInfo baseAICalcSystemInfo in this.Infos)
		{
			if (baseAICalcSystemInfo.Name == system.Name)
			{
				this.Infos.Remove(baseAICalcSystemInfo);
				break;
			}
		}
		this.Infos.Add(system);
	}

	// Token: 0x06002981 RID: 10625 RVA: 0x0031CEC4 File Offset: 0x0031B0C4
	public static AICalculationsInfo CreateOrFind()
	{
		AICalculationsInfo aicalculationsInfo = UnityEngine.Object.FindObjectOfType<AICalculationsInfo>();
		if (aicalculationsInfo != null)
		{
			if (aicalculationsInfo.transform.parent != null)
			{
				Debug.LogError(string.Format("Error AICalculationsInfo creates:{0}", aicalculationsInfo.transform.parent.gameObject));
			}
			return aicalculationsInfo;
		}
		if (aicalculationsInfo == null)
		{
			aicalculationsInfo = new GameObject("AICalculationsInfo").AddComponent<AICalculationsInfo>();
			BotZone botZone = UnityEngine.Object.FindObjectOfType<BotZone>();
			aicalculationsInfo.transform.SetParent(botZone.transform);
			aicalculationsInfo.transform.SetParent(null);
		}
		return aicalculationsInfo;
	}

	// Token: 0x06002982 RID: 10626 RVA: 0x0031CF54 File Offset: 0x0031B154
	public static void UnSuccess(EAICalcSystem type)
	{
		AICalculationsInfo.Class292 @class = new AICalculationsInfo.Class292();
		@class.type = type;
		AICalculationsInfo.CreateOrFind().Infos.FirstOrDefault(new Func<BaseAICalcSystemInfo, bool>(@class.method_0)).Success = false;
	}

	// Token: 0x06002983 RID: 10627 RVA: 0x0031CF94 File Offset: 0x0031B194
	public bool HaveErrors()
	{
		using (List<BaseAICalcSystemInfo>.Enumerator enumerator = this.Infos.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.Success)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0400211F RID: 8479
	public List<BaseAICalcSystemInfo> Infos = new List<BaseAICalcSystemInfo>();

	// Token: 0x020022EC RID: 8940
	[CompilerGenerated]
	public class Class292
	{
		// Token: 0x06010F68 RID: 69480 RVA: 0x002308E0 File Offset: 0x0022EAE0
		public bool method_0(BaseAICalcSystemInfo x)
		{
			return x.Name == this.type;
		}

		// Token: 0x0400D204 RID: 53764
		public EAICalcSystem type;
	}
}
