using System;
using EFT;
using UnityEngine;

// Token: 0x020003DF RID: 991
public class BotMoverDebugGameObject : MonoBehaviour
{
	// Token: 0x06002059 RID: 8281 RVA: 0x0018C54F File Offset: 0x0018A74F
	public void Init(BotOwner holder, Action<Vector3> setPostion)
	{
		this.botOwner_0 = holder;
		this.action_0 = setPostion;
		this.botOwner_0.OnIPlayerDeadOrUnspawn += this.method_0;
	}

	// Token: 0x0600205A RID: 8282 RVA: 0x0018C576 File Offset: 0x0018A776
	public void method_0(IPlayer obj)
	{
		this.bool_1 = true;
		if (this.botOwner_0 != null)
		{
			this.botOwner_0.OnIPlayerDeadOrUnspawn -= this.method_0;
		}
	}

	// Token: 0x0600205B RID: 8283 RVA: 0x002F6E40 File Offset: 0x002F5040
	public void Update()
	{
		if (this.bool_1)
		{
			return;
		}
		if (this.bool_0)
		{
			if (this.float_0 < Time.time)
			{
				this.action_0(this.vector3_1);
				this.bool_0 = false;
				return;
			}
		}
		else if (!this.botOwner_0.Mover.HasPathAndNoComplete)
		{
			if ((this.vector3_0 - base.transform.position).sqrMagnitude < 0.1f)
			{
				return;
			}
			this.vector3_0 = base.transform.position;
			this.vector3_1 = base.transform.position;
			this.float_0 = Time.time + 0.1f;
			this.bool_0 = true;
		}
	}

	// Token: 0x0600205C RID: 8284 RVA: 0x0018C5A4 File Offset: 0x0018A7A4
	public void OnDestroy()
	{
		if (this.botOwner_0 != null)
		{
			this.botOwner_0.OnIPlayerDeadOrUnspawn -= this.method_0;
		}
	}

	// Token: 0x0600205D RID: 8285 RVA: 0x0018C5CB File Offset: 0x0018A7CB
	public void OnDrawGizmosSelected()
	{
		this.botOwner_0.OnDrawGizmosSelected();
	}

	// Token: 0x04001726 RID: 5926
	private BotOwner botOwner_0;

	// Token: 0x04001727 RID: 5927
	private Vector3 vector3_0;

	// Token: 0x04001728 RID: 5928
	private Vector3 vector3_1;

	// Token: 0x04001729 RID: 5929
	private Action<Vector3> action_0;

	// Token: 0x0400172A RID: 5930
	private float float_0;

	// Token: 0x0400172B RID: 5931
	private bool bool_0;

	// Token: 0x0400172C RID: 5932
	private bool bool_1;
}
