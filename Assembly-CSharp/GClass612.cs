using System;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020004AB RID: 1195
public class GClass612
{
	// Token: 0x06002886 RID: 10374 RVA: 0x00191A99 File Offset: 0x0018FC99
	public GClass612()
	{
	}

	// Token: 0x06002887 RID: 10375 RVA: 0x00314BEC File Offset: 0x00312DEC
	public GClass612(string Name, float PriorityScatter1meter, float PriorityScatter10meter, float PriorityScatter100meter)
	{
		this.Name = Name;
		this.PriorityScatter1meter = PriorityScatter1meter;
		this.PriorityScatter10meter = PriorityScatter10meter;
		this.PriorityScatter100meter = PriorityScatter100meter;
	}

	// Token: 0x06002888 RID: 10376 RVA: 0x00314C40 File Offset: 0x00312E40
	public GClass612(GClass612 sc, [CanBeNull] BotPresetClass botPreset)
	{
		float num = 1f;
		this.Name = sc.Name;
		this.PriorityScatter1meter = sc.PriorityScatter1meter * num;
		this.PriorityScatter10meter = sc.PriorityScatter10meter * num;
		this.PriorityScatter100meter = sc.PriorityScatter100meter * num;
	}

	// Token: 0x06002889 RID: 10377 RVA: 0x00314CB0 File Offset: 0x00312EB0
	public void Check(BotGlobalsScatteringSettings settings)
	{
		if (this.PriorityScatter1meter < settings.MinScatter)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"PriorityScatter1meter is bad cause ",
				this.PriorityScatter1meter.ToString(),
				"  settings.MinScatter:",
				settings.MinScatter.ToString(),
				"  name:",
				this.Name
			}));
		}
		if (this.PriorityScatter10meter < settings.MinScatter)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"PriorityScatter10meter is bad cause ",
				this.PriorityScatter10meter.ToString(),
				"  settings.MinScatter:",
				settings.MinScatter.ToString(),
				"  name:",
				this.Name
			}));
		}
		if (this.PriorityScatter100meter < settings.MinScatter)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"PriorityScatter100meter is bad cause ",
				this.PriorityScatter100meter.ToString(),
				"  settings.MinScatter:",
				settings.MinScatter.ToString(),
				"  name:",
				this.Name
			}));
		}
	}

	// Token: 0x04001C31 RID: 7217
	public string Name;

	// Token: 0x04001C32 RID: 7218
	public float PriorityScatter1meter = 0.2f;

	// Token: 0x04001C33 RID: 7219
	public float PriorityScatter10meter = 0.1f;

	// Token: 0x04001C34 RID: 7220
	public float PriorityScatter100meter = 0.03f;
}
