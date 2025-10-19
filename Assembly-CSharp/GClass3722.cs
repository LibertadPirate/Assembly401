using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive.SecretExfiltrations;

// Token: 0x02001D29 RID: 7465
public class GClass3722 : GClass3721
{
	// Token: 0x0600E4A5 RID: 58533 RVA: 0x005A6424 File Offset: 0x005A4624
	public GClass3722(ExfiltrationControllerClass exfiltrationController) : base(exfiltrationController)
	{
		this.Action_0 = (Action)Delegate.Combine(this.Action_0, GlobalEventHandlerClass.Instance.SubscribeOnEvent<SecretExfiltrationPointFoundShareEvent>(new Action<SecretExfiltrationPointFoundShareEvent>(this.method_1)));
		foreach (SecretExfiltrationPoint secretExfiltrationPoint in exfiltrationController.SecretExfiltrationPoints)
		{
			secretExfiltrationPoint.OnPointFoundEvent = (Action<string, bool>)Delegate.Combine(secretExfiltrationPoint.OnPointFoundEvent, new Action<string, bool>(this.method_0));
		}
	}

	// Token: 0x0600E4A6 RID: 58534 RVA: 0x005A64A0 File Offset: 0x005A46A0
	public void method_0(string exitName, bool shareExit)
	{
		Player myPlayer = GamePlayerOwner.MyPlayer;
		GlobalEventHandlerClass.Instance.CreateCommonEvent<SecretExfiltrationPointFoundSyncEvent>().Invoke(myPlayer.Id, exitName, shareExit);
	}

	// Token: 0x0600E4A7 RID: 58535 RVA: 0x005A64CC File Offset: 0x005A46CC
	public void method_1(SecretExfiltrationPointFoundShareEvent data)
	{
		GClass3722.Class2720 @class = new GClass3722.Class2720();
		@class.data = data;
		if (this.method_2(@class.data.TeamId, @class.data.GroupId))
		{
			SecretExfiltrationPoint secretExfiltrationPoint = base.ExfiltrationControllerClass.SecretExfiltrationPoints.FirstOrDefault(new Func<SecretExfiltrationPoint, bool>(@class.method_0));
			if (secretExfiltrationPoint)
			{
				secretExfiltrationPoint.ExternalDiscoverOfPoint(true);
			}
		}
	}

	// Token: 0x0600E4A8 RID: 58536 RVA: 0x005A6530 File Offset: 0x005A4730
	public bool method_2(string teamId, string groupId)
	{
		if (teamId != null && groupId != null)
		{
			Player myPlayer = GamePlayerOwner.MyPlayer;
			return myPlayer != null && myPlayer.TeamId != null && myPlayer.GroupId != null && myPlayer.TeamId.Equals(teamId) && myPlayer.GroupId.Equals(groupId);
		}
		return false;
	}

	// Token: 0x0600E4A9 RID: 58537 RVA: 0x005A6584 File Offset: 0x005A4784
	public override void Dispose()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		foreach (SecretExfiltrationPoint secretExfiltrationPoint in base.ExfiltrationControllerClass.SecretExfiltrationPoints)
		{
			secretExfiltrationPoint.OnPointFoundEvent = (Action<string, bool>)Delegate.Remove(secretExfiltrationPoint.OnPointFoundEvent, new Action<string, bool>(this.method_0));
		}
	}

	// Token: 0x0400ACB4 RID: 44212
	[NonSerialized]
	public Action Action_0;

	// Token: 0x02003395 RID: 13205
	[CompilerGenerated]
	public class Class2720
	{
		// Token: 0x060148B7 RID: 84151 RVA: 0x0025705A File Offset: 0x0025525A
		public bool method_0(SecretExfiltrationPoint point)
		{
			return point.Settings.Name.Equals(this.data.ExitName);
		}

		// Token: 0x0401135A RID: 70490
		public SecretExfiltrationPointFoundShareEvent data;
	}
}
