using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.LowLevel;

// Token: 0x0200055D RID: 1373
public abstract class GClass660
{
	// Token: 0x06002C8C RID: 11404 RVA: 0x003274F0 File Offset: 0x003256F0
	public static bool smethod_0(PlayerLoopSystem root, Type type, out PlayerLoopSystem playerLoopSystem)
	{
		if (root.type == type)
		{
			playerLoopSystem = root;
			return true;
		}
		if (root.subSystemList != null)
		{
			PlayerLoopSystem[] subSystemList = root.subSystemList;
			for (int i = 0; i < subSystemList.Length; i++)
			{
				if (GClass660.smethod_0(subSystemList[i], type, out playerLoopSystem))
				{
					return true;
				}
			}
		}
		playerLoopSystem = default(PlayerLoopSystem);
		return false;
	}

	// Token: 0x06002C8D RID: 11405 RVA: 0x00327550 File Offset: 0x00325750
	public static bool FindParentPlayerLoopSystem(PlayerLoopSystem root, Type type, out PlayerLoopSystem playerLoopSystem, out int index)
	{
		playerLoopSystem = default(PlayerLoopSystem);
		index = -1;
		if (root.type == type)
		{
			string str = "No parent for ";
			Type type2 = root.type;
			Debug.LogError(str + ((type2 != null) ? type2.ToString() : null));
			return false;
		}
		if (root.subSystemList != null)
		{
			for (int i = 0; i < root.subSystemList.Length; i++)
			{
				PlayerLoopSystem playerLoopSystem2 = root.subSystemList[i];
				if (playerLoopSystem2.type == type)
				{
					playerLoopSystem = root;
					index = i;
					return true;
				}
				if (GClass660.FindParentPlayerLoopSystem(playerLoopSystem2, type, out playerLoopSystem, out index))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002C8E RID: 11406 RVA: 0x003275EC File Offset: 0x003257EC
	public static bool smethod_1(PlayerLoopSystem searchRoot, PlayerLoopSystem playerLoopSystem)
	{
		if (searchRoot.type == playerLoopSystem.type)
		{
			Debug.LogError("root == playerLoopSystem");
			return false;
		}
		if (searchRoot.subSystemList != null)
		{
			for (int i = 0; i < searchRoot.subSystemList.Length; i++)
			{
				PlayerLoopSystem playerLoopSystem2 = searchRoot.subSystemList[i];
				if (playerLoopSystem2.type == playerLoopSystem.type)
				{
					searchRoot.subSystemList[i] = playerLoopSystem;
					return true;
				}
				if (GClass660.smethod_1(playerLoopSystem2, playerLoopSystem))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002C8F RID: 11407 RVA: 0x001944F8 File Offset: 0x001926F8
	public static bool smethod_2(PlayerLoopSystem playerLoopSystem, PlayerLoopSystem[] subSystemList)
	{
		playerLoopSystem.subSystemList = subSystemList;
		if (GClass660.smethod_1(GClass660.PlayerLoopSystem_0, playerLoopSystem))
		{
			PlayerLoop.SetPlayerLoop(GClass660.PlayerLoopSystem_0);
			return true;
		}
		Debug.LogError("Cant apply changes to edited loop system: " + playerLoopSystem.type.FullName);
		return false;
	}

	// Token: 0x06002C90 RID: 11408 RVA: 0x00327670 File Offset: 0x00325870
	public static void InsertAsSubSystem(Type rootType, PlayerLoopSystem newSystem, GClass660.EOrderType orderType)
	{
		PlayerLoopSystem playerLoopSystem;
		if (GClass660.smethod_0(GClass660.PlayerLoopSystem_0, rootType, out playerLoopSystem))
		{
			List<PlayerLoopSystem> list = (playerLoopSystem.subSystemList != null) ? playerLoopSystem.subSystemList.ToList<PlayerLoopSystem>() : new List<PlayerLoopSystem>();
			if (orderType == GClass660.EOrderType.First)
			{
				list.Insert(0, newSystem);
			}
			else if (orderType == GClass660.EOrderType.Last)
			{
				list.Add(newSystem);
			}
			GClass660.smethod_2(playerLoopSystem, list.ToArray());
			return;
		}
		Debug.LogError("Cant find root system: " + rootType.FullName);
	}

	// Token: 0x06002C91 RID: 11409 RVA: 0x003276E4 File Offset: 0x003258E4
	public static void InsertAsSiblingSystem(Type siblingType, PlayerLoopSystem newSystem, GClass660.EOrderType orderType)
	{
		PlayerLoopSystem playerLoopSystem;
		int num;
		if (GClass660.FindParentPlayerLoopSystem(GClass660.PlayerLoopSystem_0, siblingType, out playerLoopSystem, out num))
		{
			List<PlayerLoopSystem> list = (playerLoopSystem.subSystemList != null) ? playerLoopSystem.subSystemList.ToList<PlayerLoopSystem>() : new List<PlayerLoopSystem>();
			int index = -1;
			if (orderType == GClass660.EOrderType.First)
			{
				index = num;
			}
			else if (orderType == GClass660.EOrderType.Last)
			{
				index = num + 1;
			}
			list.Insert(index, newSystem);
			GClass660.smethod_2(playerLoopSystem, list.ToArray());
			return;
		}
		Debug.LogError("Cant find parent system for: " + siblingType.FullName);
	}

	// Token: 0x06002C92 RID: 11410 RVA: 0x0032775C File Offset: 0x0032595C
	public static bool smethod_3(PlayerLoopSystem searchRoot, Type removeSystemType)
	{
		if (searchRoot.type == removeSystemType)
		{
			Debug.LogError("root == removeSystemType");
			return false;
		}
		List<PlayerLoopSystem> list = (searchRoot.subSystemList != null) ? searchRoot.subSystemList.ToList<PlayerLoopSystem>() : new List<PlayerLoopSystem>();
		for (int i = 0; i < list.Count; i++)
		{
			PlayerLoopSystem playerLoopSystem = list[i];
			if (playerLoopSystem.type == removeSystemType)
			{
				list.RemoveAt(i);
				searchRoot.subSystemList = list.ToArray();
				return GClass660.smethod_2(searchRoot, list.ToArray());
			}
			if (GClass660.smethod_3(playerLoopSystem, removeSystemType))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002C93 RID: 11411 RVA: 0x00194536 File Offset: 0x00192736
	public static void RemoveLoopSystem(Type removeSystemType)
	{
		if (GClass660.smethod_3(GClass660.PlayerLoopSystem_0, removeSystemType))
		{
			PlayerLoop.SetPlayerLoop(GClass660.PlayerLoopSystem_0);
			return;
		}
		Debug.LogError("Cant delete system type: " + removeSystemType.FullName);
	}

	// Token: 0x06002C94 RID: 11412 RVA: 0x00194565 File Offset: 0x00192765
	public static bool FindPlayerLoopSystem(Type type, out PlayerLoopSystem playerLoopSystem)
	{
		return GClass660.smethod_0(GClass660.PlayerLoopSystem_0, type, out playerLoopSystem);
	}

	// Token: 0x06002C95 RID: 11413 RVA: 0x003277F8 File Offset: 0x003259F8
	public static void PrintAllPlayerLoopSystems()
	{
		StringBuilder stringBuilder = new StringBuilder();
		GClass660.smethod_4(GClass660.PlayerLoopSystem_0, stringBuilder, "");
		Debug.LogFormat("PlayerLoopSystems:\n{0}", new object[]
		{
			stringBuilder
		});
	}

	// Token: 0x06002C96 RID: 11414 RVA: 0x00327830 File Offset: 0x00325A30
	public static void smethod_4(PlayerLoopSystem playerLoopSystem, StringBuilder output, string indent = "")
	{
		if (playerLoopSystem.subSystemList == null)
		{
			return;
		}
		foreach (PlayerLoopSystem playerLoopSystem2 in playerLoopSystem.subSystemList)
		{
			output.AppendFormat("{0}{1}\n", indent, playerLoopSystem2.type.FullName);
			GClass660.smethod_4(playerLoopSystem2, output, indent + "\t");
		}
	}

	// Token: 0x06002C97 RID: 11415 RVA: 0x00194573 File Offset: 0x00192773
	public static void ResetGameLoop()
	{
		PlayerLoop.SetPlayerLoop(PlayerLoop.GetDefaultPlayerLoop());
	}

	// Token: 0x040023A4 RID: 9124
	[NonSerialized]
	public static PlayerLoopSystem PlayerLoopSystem_0 = PlayerLoop.GetDefaultPlayerLoop();

	// Token: 0x02002342 RID: 9026
	public enum EOrderType
	{
		// Token: 0x0400D38F RID: 54159
		First,
		// Token: 0x0400D390 RID: 54160
		Last
	}
}
