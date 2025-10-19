using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x0200021A RID: 538
public class BotDoorsController : MonoBehaviour
{
	// Token: 0x06000CDD RID: 3293 RVA: 0x0029B534 File Offset: 0x00299734
	public void method_0()
	{
		foreach (NavMeshDoorLink navMeshDoorLink in this._navMeshDoorLinks)
		{
			if (navMeshDoorLink.Door != null)
			{
				navMeshDoorLink.SetAllCarvers(false);
				EDoorState doorState = navMeshDoorLink.Door.DoorState;
				if (doorState - EDoorState.Locked > 1 && doorState == EDoorState.Open)
				{
					navMeshDoorLink.Carver_Opened.carving = true;
				}
			}
		}
	}

	// Token: 0x06000CDE RID: 3294 RVA: 0x0029B5B8 File Offset: 0x002997B8
	public void RefreshData(BotsController bc)
	{
		if (this._navMeshDoorLinks == null)
		{
			this._navMeshDoorLinks = UnityEngine.Object.FindObjectsOfType<NavMeshDoorLink>().Where(new Func<NavMeshDoorLink, bool>(BotDoorsController.Class151.class151_0.method_0)).ToList<NavMeshDoorLink>();
		}
		Door[] source = GClass870.FindUnityObjectsOfType<Door>();
		using (List<NavMeshDoorLink>.Enumerator enumerator = this._navMeshDoorLinks.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				BotDoorsController.Class152 @class = new BotDoorsController.Class152();
				@class.link = enumerator.Current;
				Door door = source.FirstOrDefault(new Func<Door, bool>(@class.method_0));
				if (door == null)
				{
					BotDoorsController.Class153 class2 = new BotDoorsController.Class153();
					class2.pos = @class.link.transform.position;
					door = source.Aggregate(new Func<Door, Door, Door>(class2.method_0));
					float sqrMagnitude = (@class.link.transform.position - door.transform.position).sqrMagnitude;
				}
				@class.link.Init(bc);
				@class.link.SetDoor(door, true);
			}
		}
		this.method_0();
	}

	// Token: 0x06000CDF RID: 3295 RVA: 0x0029B6F0 File Offset: 0x002998F0
	public void PreCalcRefresh()
	{
		this._navMeshDoorLinks = new List<NavMeshDoorLink>();
		foreach (object obj in base.transform)
		{
			UnityEngine.Object.DestroyImmediate(((Transform)obj).gameObject);
		}
	}

	// Token: 0x06000CE0 RID: 3296 RVA: 0x0029B758 File Offset: 0x00299958
	public void Update()
	{
		if (this._navMeshDoorLinks == null)
		{
			return;
		}
		for (int i = 0; i < this._navMeshDoorLinks.Count; i++)
		{
			this._navMeshDoorLinks[i].ManualUpdate();
		}
	}

	// Token: 0x06000CE1 RID: 3297 RVA: 0x0029B798 File Offset: 0x00299998
	public static BotDoorsController CreateOrFind(bool doErrorMsg)
	{
		BotDoorsController botDoorsController = UnityEngine.Object.FindObjectOfType<BotDoorsController>();
		if (botDoorsController != null)
		{
			return botDoorsController;
		}
		botDoorsController = new GameObject("BotDoorsController").AddComponent<BotDoorsController>();
		BotZone botZone = UnityEngine.Object.FindObjectOfType<BotZone>();
		if (botZone != null)
		{
			botDoorsController.transform.SetParent(botZone.transform.parent);
		}
		return botDoorsController;
	}

	// Token: 0x04000B46 RID: 2886
	public List<NavMeshDoorLink> _navMeshDoorLinks;

	// Token: 0x02002248 RID: 8776
	[CompilerGenerated]
	[Serializable]
	public class Class151
	{
		// Token: 0x06010DEF RID: 69103 RVA: 0x0022F72B File Offset: 0x0022D92B
		public bool method_0(NavMeshDoorLink x)
		{
			return x != null;
		}

		// Token: 0x0400D054 RID: 53332
		public static readonly BotDoorsController.Class151 class151_0 = new BotDoorsController.Class151();

		// Token: 0x0400D055 RID: 53333
		public static Func<NavMeshDoorLink, bool> func_0;
	}

	// Token: 0x02002249 RID: 8777
	[CompilerGenerated]
	public class Class152
	{
		// Token: 0x06010DF1 RID: 69105 RVA: 0x0022F73C File Offset: 0x0022D93C
		public bool method_0(Door x)
		{
			return x.Id == this.link.DoorId;
		}

		// Token: 0x0400D056 RID: 53334
		public NavMeshDoorLink link;
	}

	// Token: 0x0200224A RID: 8778
	[CompilerGenerated]
	public class Class153
	{
		// Token: 0x06010DF3 RID: 69107 RVA: 0x00644B88 File Offset: 0x00642D88
		public Door method_0(Door x1, Door x2)
		{
			if ((x1.transform.position - this.pos).magnitude > (x2.transform.position - this.pos).magnitude)
			{
				return x2;
			}
			return x1;
		}

		// Token: 0x0400D057 RID: 53335
		public Vector3 pos;
	}
}
