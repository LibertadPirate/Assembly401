using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020001CC RID: 460
public class GClass709 : LoggerClass
{
	// Token: 0x1700027C RID: 636
	// (get) Token: 0x06000A75 RID: 2677 RVA: 0x0017C8A7 File Offset: 0x0017AAA7
	public static GClass709 Instance { get; } = new GClass709();

	// Token: 0x06000A76 RID: 2678 RVA: 0x0017C8AE File Offset: 0x0017AAAE
	public GClass709() : base("ai_decision", LoggerMode.Add, false)
	{
	}

	// Token: 0x06000A77 RID: 2679 RVA: 0x002915A8 File Offset: 0x0028F7A8
	public void LogRaycast(RaycastHit hit, string sourceFunction, BotOwner owner = null)
	{
		if (hit.collider == null)
		{
			base.LogInfo("Raycast. Hit: null. Source: {0} Owner: {1} Time: {2}", new object[]
			{
				sourceFunction,
				(owner != null) ? owner.name : null,
				Time.time
			});
			return;
		}
		base.LogInfo("Raycast. Hit: {0} Layer:{1} Source: {2} Owner: {3} Time: {4}", new object[]
		{
			hit.collider.gameObject.name,
			hit.collider.gameObject.layer,
			sourceFunction,
			(owner != null) ? owner.name : null,
			Time.time
		});
	}

	// Token: 0x040008BB RID: 2235
	[CompilerGenerated]
	[NonSerialized]
	public static GClass709 Gclass709_0;
}
