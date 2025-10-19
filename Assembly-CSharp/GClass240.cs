using System;
using EFT;
using UnityEngine;

// Token: 0x020001B6 RID: 438
public class GClass240 : GClass239
{
	// Token: 0x06000A18 RID: 2584 RVA: 0x0017C45B File Offset: 0x0017A65B
	public GClass240(BotOwner bot) : base(bot)
	{
		this.method_18();
	}

	// Token: 0x06000A19 RID: 2585 RVA: 0x0028FDAC File Offset: 0x0028DFAC
	public void method_18()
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
		this.GameObject_0 = GameObject.Find("ShuttleLookAt");
		this.Bool_5 = (this.GameObject_0 != null);
		if (gameObject != null && gameObject2 != null)
		{
			this.Transform_0 = gameObject.transform;
			this.Transform_1 = gameObject2.transform;
			this.Bool_6 = true;
		}
		else if (DebugBotData.UseDebugData && DebugBotData.Instance.DebugBrain)
		{
			this.BotOwner_0.Mover.Stop();
			Debug.LogError("SHUTTLE MOVE CAN'T BE EXECUTED!   pls create right objects (look at this cs file to understand)");
		}
		if (this.Transform_2 == null)
		{
			return;
		}
		this.Transform_2 = this.Transform_0;
		this.BotOwner_0.GoToSomePointData.SetPoint(this.Transform_2.position);
	}

	// Token: 0x06000A1A RID: 2586 RVA: 0x0028FEAC File Offset: 0x0028E0AC
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.Bool_6)
		{
			if ((this.BotOwner_0.GoToSomePointData.Point - this.BotOwner_0.Position).sqrMagnitude < 1f)
			{
				this.method_19();
			}
			if (!this.BotOwner_0.Mover.HasPathAndNoComplete || !this.BotOwner_0.GoToSomePointData.HaveTarget())
			{
				if (this.Float_17 > Time.time)
				{
					return;
				}
				this.Float_17 = Time.time + 2f;
				if (this.Transform_2 == null)
				{
					this.Transform_2 = this.Transform_0;
				}
				if (this.Transform_2 == null)
				{
					Debug.LogError("can't set taregt");
					return;
				}
				this.BotOwner_0.GoToSomePointData.SetPoint(this.Transform_2.position);
			}
			base.UpdateNodeByBrain(data);
			return;
		}
		if (this.Float_16 > Time.time)
		{
			return;
		}
		this.method_18();
		this.Float_16 = Time.time + 2f;
	}

	// Token: 0x06000A1B RID: 2587 RVA: 0x0028FFB4 File Offset: 0x0028E1B4
	public void method_19()
	{
		if (this.Float_16 > Time.time)
		{
			return;
		}
		this.Float_16 = Time.time + 2f;
		if (this.Transform_2 == this.Transform_0)
		{
			this.Transform_2 = this.Transform_1;
		}
		else
		{
			this.Transform_2 = this.Transform_0;
		}
		if (this.Bool_4)
		{
			this.BotOwner_0.SetPose(0f);
		}
		this.BotOwner_0.StopMove();
		this.Bool_3 = false;
		this.BotOwner_0.GoToSomePointData.SetPoint(this.Transform_2.position);
	}

	// Token: 0x0400086E RID: 2158
	public bool NoSprint;

	// Token: 0x0400086F RID: 2159
	[NonSerialized]
	public float Float_14;

	// Token: 0x04000870 RID: 2160
	[NonSerialized]
	public float Float_15;

	// Token: 0x04000871 RID: 2161
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04000872 RID: 2162
	[NonSerialized]
	public bool Bool_4 = true;

	// Token: 0x04000873 RID: 2163
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04000874 RID: 2164
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04000875 RID: 2165
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04000876 RID: 2166
	[NonSerialized]
	public Transform Transform_1;

	// Token: 0x04000877 RID: 2167
	[NonSerialized]
	public Transform Transform_2;

	// Token: 0x04000878 RID: 2168
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x04000879 RID: 2169
	[NonSerialized]
	public float Float_16;

	// Token: 0x0400087A RID: 2170
	[NonSerialized]
	public float Float_17;
}
