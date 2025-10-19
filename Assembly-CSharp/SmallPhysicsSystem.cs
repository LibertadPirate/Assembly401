using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020005C8 RID: 1480
public class SmallPhysicsSystem : MonoBehaviour
{
	// Token: 0x1700081F RID: 2079
	// (get) Token: 0x0600307B RID: 12411 RVA: 0x00333C64 File Offset: 0x00331E64
	public static SmallPhysicsSystem Instance
	{
		get
		{
			if (SmallPhysicsSystem.bool_0)
			{
				return null;
			}
			object obj = SmallPhysicsSystem.object_0;
			SmallPhysicsSystem result;
			lock (obj)
			{
				if (SmallPhysicsSystem.smallPhysicsSystem_0 == null)
				{
					GameObject gameObject = new GameObject();
					SmallPhysicsSystem.smallPhysicsSystem_0 = gameObject.AddComponent<SmallPhysicsSystem>();
					gameObject.name = "SmallPhysicsSystem";
				}
				result = SmallPhysicsSystem.smallPhysicsSystem_0;
			}
			return result;
		}
	}

	// Token: 0x0600307C RID: 12412 RVA: 0x00196C29 File Offset: 0x00194E29
	public void Awake()
	{
		this.float_5 = 25f;
		this.float_2 = Time.realtimeSinceStartup;
	}

	// Token: 0x0600307D RID: 12413 RVA: 0x00196C41 File Offset: 0x00194E41
	public void AddObject(SmallPhysicsObject smallPhysicsObject)
	{
		this.list_0.Add(smallPhysicsObject);
	}

	// Token: 0x0600307E RID: 12414 RVA: 0x00196C4F File Offset: 0x00194E4F
	public void RemoveObject(SmallPhysicsObject smallPhysicsObject)
	{
		this.list_0.Remove(smallPhysicsObject);
	}

	// Token: 0x0600307F RID: 12415 RVA: 0x00333CD4 File Offset: 0x00331ED4
	public void Update()
	{
		this.int_0++;
		if (this.int_1 == 0)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup - this.float_2 < 0.2f)
			{
				return;
			}
			this.float_3 = (float)this.int_0 / (realtimeSinceStartup - this.float_2);
			this.int_0 = 0;
			this.float_2 = realtimeSinceStartup;
			this.float_4 = (float)this.list_0.Count / 0.2f / this.float_3;
		}
		List<IPlayer> registeredPlayers = Singleton<GameWorld>.Instance.RegisteredPlayers;
		int num = this.int_1;
		while (this.int_1 < this.list_0.Count && (float)(this.int_1 - num) <= this.float_4)
		{
			SmallPhysicsObject smallPhysicsObject = this.list_0[this.int_1];
			foreach (IPlayer player in registeredPlayers)
			{
				if (player != null && (player.Position - smallPhysicsObject.gameObject.transform.position).sqrMagnitude < this.float_5)
				{
					smallPhysicsObject.UpdatePhysics();
					break;
				}
			}
			this.int_1++;
		}
		if (this.int_1 + 1 >= this.list_0.Count)
		{
			this.int_1 = 0;
		}
	}

	// Token: 0x06003080 RID: 12416 RVA: 0x00196C5E File Offset: 0x00194E5E
	public void OnApplicationQuit()
	{
		SmallPhysicsSystem.bool_0 = true;
	}

	// Token: 0x0400264A RID: 9802
	private const float float_0 = 0.2f;

	// Token: 0x0400264B RID: 9803
	private const float float_1 = 5f;

	// Token: 0x0400264C RID: 9804
	private static SmallPhysicsSystem smallPhysicsSystem_0;

	// Token: 0x0400264D RID: 9805
	private static bool bool_0 = false;

	// Token: 0x0400264E RID: 9806
	private static object object_0 = new object();

	// Token: 0x0400264F RID: 9807
	private List<SmallPhysicsObject> list_0 = new List<SmallPhysicsObject>(300);

	// Token: 0x04002650 RID: 9808
	private float float_2;

	// Token: 0x04002651 RID: 9809
	private int int_0;

	// Token: 0x04002652 RID: 9810
	private float float_3 = 30f;

	// Token: 0x04002653 RID: 9811
	private float float_4;

	// Token: 0x04002654 RID: 9812
	private float float_5;

	// Token: 0x04002655 RID: 9813
	private int int_1;
}
