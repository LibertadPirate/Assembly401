using System;
using System.Linq;
using Comfort.Common;
using Diz.Binding;

// Token: 0x02001FEC RID: 8172
public class GroupPlayerViewModelClass : GroupPlayerDataClass, IUpdatable<GroupPlayerViewModelClass>
{
	// Token: 0x17002A2D RID: 10797
	// (get) Token: 0x0600FCD9 RID: 64729 RVA: 0x00222D33 File Offset: 0x00220F33
	public bool HasAccessToCoop
	{
		get
		{
			return this.Info.HasCoopExtension || Singleton<BackendConfigSettingsClass>.Instance.CoopSettings.AvailableVersions.Contains(this.Info.GameVersion);
		}
	}

	// Token: 0x0600FCDA RID: 64730 RVA: 0x00222D63 File Offset: 0x00220F63
	public GroupPlayerViewModelClass(GroupPlayerDataClass player)
	{
		this.UpdateFromAnotherItem(player);
	}

	// Token: 0x0600FCDB RID: 64731 RVA: 0x00222D93 File Offset: 0x00220F93
	public bool Compare(GroupPlayerViewModelClass other)
	{
		return other.Id == this.Id;
	}

	// Token: 0x0600FCDC RID: 64732 RVA: 0x00222DA6 File Offset: 0x00220FA6
	public void UpdateFromAnotherItem(GroupPlayerViewModelClass other)
	{
		this.UpdateFromAnotherItem(other);
	}

	// Token: 0x0600FCDD RID: 64733 RVA: 0x00222DAF File Offset: 0x00220FAF
	public void UpdateReadyStatus(bool ready, bool removeVisual = true)
	{
		if (this.IsReady == ready)
		{
			return;
		}
		this.IsReady = ready;
		if (!ready && removeVisual)
		{
			this.method_2(null);
		}
		BindableEvent statusChanged = this.StatusChanged;
		if (statusChanged == null)
		{
			return;
		}
		statusChanged.Invoke();
	}

	// Token: 0x0600FCDE RID: 64734 RVA: 0x00222DE1 File Offset: 0x00220FE1
	public void method_2(LastPlayerStateClass playerVisualRepresentation)
	{
		if (this.PlayerVisualRepresentation == playerVisualRepresentation)
		{
			return;
		}
		this.PlayerVisualRepresentation = playerVisualRepresentation;
		BindableEvent visualChanged = this.VisualChanged;
		if (visualChanged == null)
		{
			return;
		}
		visualChanged.Invoke();
	}

	// Token: 0x0600FCDF RID: 64735 RVA: 0x005FFD30 File Offset: 0x005FDF30
	public void UpdateFromAnotherItem(GroupPlayerDataClass other)
	{
		this.Id = other.Id;
		this.AccountId = other.AccountId;
		this.Info = other.Info;
		this.IsLeader = other.IsLeader;
		this.LookingForGroup = other.LookingForGroup;
		this.method_2(other.PlayerVisualRepresentation);
		this.UpdateReadyStatus(other.IsReady, true);
		this.InfoChanged.Invoke();
	}

	// Token: 0x0600FCE0 RID: 64736 RVA: 0x00222E04 File Offset: 0x00221004
	public GroupPlayerViewModelClass Clone()
	{
		return new GroupPlayerViewModelClass(this);
	}

	// Token: 0x0400C215 RID: 49685
	[NonSerialized]
	public readonly BindableEvent InfoChanged = new BindableEvent();

	// Token: 0x0400C216 RID: 49686
	[NonSerialized]
	public readonly BindableEvent VisualChanged = new BindableEvent();

	// Token: 0x0400C217 RID: 49687
	[NonSerialized]
	public readonly BindableEvent StatusChanged = new BindableEvent();
}
