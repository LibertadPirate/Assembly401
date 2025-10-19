using System;
using EFT;
using UnityEngine;

// Token: 0x020001B5 RID: 437
public class GClass253 : GClass200<GClass26>
{
	// Token: 0x06000A14 RID: 2580 RVA: 0x0028FA08 File Offset: 0x0028DC08
	public GClass253(BotOwner bot) : base(bot)
	{
		ShuttleMoveDebugObject[] array = GClass870.FindUnityObjectsOfType<ShuttleMoveDebugObject>();
		GameObject gameObject;
		GameObject gameObject2;
		if (array.Length >= 2)
		{
			gameObject = array[0].gameObject;
			gameObject2 = array[1].gameObject;
		}
		else
		{
			gameObject = GameObject.Find("Shuttle1");
			gameObject2 = GameObject.Find("Shuttle2");
		}
		this.Gclass178_0 = new GClass183(bot);
		this.GameObject_0 = GameObject.Find("ShuttleLookAt");
		this.Bool_2 = (this.GameObject_0 != null);
		if (gameObject != null && gameObject2 != null)
		{
			this.Transform_0 = gameObject.transform;
			this.Transform_1 = gameObject2.transform;
			this.Bool_3 = true;
		}
		else if (DebugBotData.UseDebugData && DebugBotData.Instance.DebugBrain)
		{
			Debug.LogError("SHUTTLE MOVE CAN'T BE EXECUTED!   pls create right objects (look at this cs file to understand)");
		}
		this.Transform_2 = this.Transform_0;
	}

	// Token: 0x06000A15 RID: 2581 RVA: 0x0028FAF0 File Offset: 0x0028DCF0
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (!this.Bool_3)
		{
			return;
		}
		this.method_5();
		if (this.Bool_0)
		{
			if (this.WithDoor)
			{
				bool val = base.method_0(true) == DoorInteractionStatus.CanRun;
				if (this.NoSprint)
				{
					this.BotOwner_0.Sprint(false, true);
				}
				else
				{
					this.BotOwner_0.Sprint(val, true);
				}
			}
			else
			{
				this.BotOwner_0.Sprint(!this.NoSprint, true);
			}
		}
		Vector3 vector = this.BotOwner_0.Position - this.Transform_2.position;
		if (this.Bool_2)
		{
			this.BotOwner_0.Mover.SetTargetMoveSpeed(this.GameObject_0.transform.lossyScale.x);
		}
		else
		{
			this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		}
		vector.y = ((Math.Abs(vector.y) > 1f) ? vector.y : 0f);
		this.Float_1 = vector.magnitude;
		if (this.Bool_4)
		{
			this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
		}
		else if (this.Bool_2 && this.NoSprint)
		{
			this.BotOwner_0.Steering.LookToPoint(this.GameObject_0.transform.position);
		}
		else if (this.Bool_0)
		{
			this.BotOwner_0.Steering.LookToMovingDirection();
		}
		else
		{
			this.BotOwner_0.Steering.LookToDirection(this.Vector3_0);
		}
		if (this.Float_1 > this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST)
		{
			return;
		}
		this.method_6();
	}

	// Token: 0x06000A16 RID: 2582 RVA: 0x0028FC9C File Offset: 0x0028DE9C
	public void method_5()
	{
		if (this.Float_2 < Time.time)
		{
			this.Float_2 = Time.time + 2f;
			this.BotOwner_0.GoToPoint(this.Transform_2.position, true, -1f, false, true, true, false, false);
			this.BotOwner_0.SetPose(1f);
			this.Bool_0 = true;
		}
	}

	// Token: 0x06000A17 RID: 2583 RVA: 0x0028FD00 File Offset: 0x0028DF00
	public void method_6()
	{
		if (!this.Bool_0)
		{
			return;
		}
		if (this.Transform_2 == this.Transform_0)
		{
			this.Transform_2 = this.Transform_1;
		}
		else
		{
			this.Transform_2 = this.Transform_0;
		}
		if (this.Bool_1)
		{
			this.BotOwner_0.SetPose(0f);
		}
		this.BotOwner_0.StopMove();
		this.Vector3_0 = new Vector3(GClass856.Random(-1f, 1f), 0f, GClass856.Random(-1f, 1f));
		this.Float_2 = Time.time + 5f;
		this.Bool_0 = false;
	}

	// Token: 0x0400085F RID: 2143
	public bool NoSprint;

	// Token: 0x04000860 RID: 2144
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000861 RID: 2145
	[NonSerialized]
	public float Float_1;

	// Token: 0x04000862 RID: 2146
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000863 RID: 2147
	[NonSerialized]
	public bool Bool_1 = true;

	// Token: 0x04000864 RID: 2148
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04000865 RID: 2149
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04000866 RID: 2150
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04000867 RID: 2151
	[NonSerialized]
	public Transform Transform_1;

	// Token: 0x04000868 RID: 2152
	[NonSerialized]
	public Transform Transform_2;

	// Token: 0x04000869 RID: 2153
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x0400086A RID: 2154
	[NonSerialized]
	public bool Bool_4 = true;

	// Token: 0x0400086B RID: 2155
	[NonSerialized]
	public GClass178 Gclass178_0;

	// Token: 0x0400086C RID: 2156
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400086D RID: 2157
	[NonSerialized]
	public Vector3 Vector3_0;
}
