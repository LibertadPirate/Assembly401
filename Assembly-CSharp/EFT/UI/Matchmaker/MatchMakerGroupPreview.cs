using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FE6 RID: 8166
	public class MatchMakerGroupPreview : UIElement
	{
		// Token: 0x0600FC95 RID: 64661 RVA: 0x005FF240 File Offset: 0x005FD440
		public void Show(string mainProfileAid, MatchmakerPlayerControllerClass matchmakerPlayersController, RaidSettings raidSettings, Func<GroupPlayerViewModelClass, bool, bool, ContextInteractionsClass> interactionsFactory)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.string_0 = mainProfileAid;
			this.matchmakerPlayerControllerClass = matchmakerPlayersController;
			this.raidSettings_0 = raidSettings;
			this.func_0 = interactionsFactory;
			this.UI.AddDisposable(matchmakerPlayersController.GroupPlayers.ItemsChanged.Bind(new Action(this.method_0)));
		}

		// Token: 0x0600FC96 RID: 64662 RVA: 0x005FF2A4 File Offset: 0x005FD4A4
		public void method_0()
		{
			List<GroupPlayerViewModelClass> list = this.matchmakerPlayerControllerClass.GroupPlayers.Where(new Func<GroupPlayerViewModelClass, bool>(this.method_3)).ToList<GroupPlayerViewModelClass>();
			for (int i = this.list_0.Count - 1; i >= list.Count; i--)
			{
				this.method_2(i);
			}
			int num = 0;
			while (num < list.Count && num < this._comradesPositions.Count && this.matchmakerPlayerControllerClass.CanShowGroupPreview)
			{
				MatchMakerPlayerPreview matchMakerPlayerPreview = this.method_1(num);
				GroupPlayerViewModelClass groupPlayerViewModelClass = list[num];
				if (matchMakerPlayerPreview.PlayerAid != groupPlayerViewModelClass.AccountId)
				{
					matchMakerPlayerPreview.Show(this.matchmakerPlayerControllerClass, this.raidSettings_0, groupPlayerViewModelClass, this.func_0(groupPlayerViewModelClass, false, true)).HandleExceptions();
					this._comradesPositions[num].TogglePlaceholder(false);
				}
				else
				{
					this._comradesPositions[num].TogglePlaceholder(false);
				}
				num++;
			}
		}

		// Token: 0x0600FC97 RID: 64663 RVA: 0x005FF3A4 File Offset: 0x005FD5A4
		public MatchMakerPlayerPreview method_1(int index)
		{
			if (this.list_0.Count > index)
			{
				return this.list_0[index];
			}
			MatchMakerPlayerPreview matchMakerPlayerPreview = UnityEngine.Object.Instantiate<MatchMakerPlayerPreview>(this._playerPreviewTemplate, this._comradesPositions[index].transform, false);
			this.list_0.Insert(index, matchMakerPlayerPreview);
			return matchMakerPlayerPreview;
		}

		// Token: 0x0600FC98 RID: 64664 RVA: 0x002229B3 File Offset: 0x00220BB3
		public MatchMakerPlayerPreview method_2(int index)
		{
			MatchMakerPlayerPreview matchMakerPlayerPreview = this.list_0[index];
			matchMakerPlayerPreview.Close();
			this._comradesPositions[index].TogglePlaceholder(true);
			return matchMakerPlayerPreview;
		}

		// Token: 0x0600FC99 RID: 64665 RVA: 0x005FF3F8 File Offset: 0x005FD5F8
		public override void Close()
		{
			while (this.list_0.Any<MatchMakerPlayerPreview>())
			{
				MatchMakerPlayerPreview matchMakerPlayerPreview = this.method_2(0);
				this.list_0.Remove(matchMakerPlayerPreview);
				UnityEngine.Object.DestroyImmediate(matchMakerPlayerPreview.GameObject);
			}
			base.Close();
		}

		// Token: 0x0600FC9B RID: 64667 RVA: 0x002229EC File Offset: 0x00220BEC
		[CompilerGenerated]
		public bool method_3(GroupPlayerViewModelClass player)
		{
			return player.AccountId != this.string_0;
		}

		// Token: 0x0400C1E7 RID: 49639
		[SerializeField]
		private List<ComradeView> _comradesPositions;

		// Token: 0x0400C1E8 RID: 49640
		[SerializeField]
		private MatchMakerPlayerPreview _playerPreviewTemplate;

		// Token: 0x0400C1E9 RID: 49641
		private string string_0;

		// Token: 0x0400C1EA RID: 49642
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;

		// Token: 0x0400C1EB RID: 49643
		private List<MatchMakerPlayerPreview> list_0 = new List<MatchMakerPlayerPreview>();

		// Token: 0x0400C1EC RID: 49644
		private Func<GroupPlayerViewModelClass, bool, bool, ContextInteractionsClass> func_0;

		// Token: 0x0400C1ED RID: 49645
		private RaidSettings raidSettings_0;
	}
}
