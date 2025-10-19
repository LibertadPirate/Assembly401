using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DCE RID: 7630
	[Serializable]
	public class SideSelectionState : GClass3745
	{
		// Token: 0x0600E9F5 RID: 59893 RVA: 0x002144E9 File Offset: 0x002126E9
		public void Init(GClass2305.GClass2307 profileData, Dictionary<EPlayerSide, Profile> profiles, SonicInfoClass materialChanger)
		{
			this.ProfileData = profileData;
			this.Profiles = profiles;
			this.MaterialChanger = materialChanger;
			this.PrepareTask = this.method_0();
			this.PrepareTask.HandleExceptions();
		}

		// Token: 0x0600E9F6 RID: 59894 RVA: 0x005B8144 File Offset: 0x005B6344
		public Task method_0()
		{
			SideSelectionState.Struct1028 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.sideSelectionState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SideSelectionState.Struct1028>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9F7 RID: 59895 RVA: 0x005B8188 File Offset: 0x005B6388
		public Task method_1(PlayerProfilePreview preview, Profile profile, float update)
		{
			SideSelectionState.Struct1027 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.sideSelectionState_0 = this;
			@struct.preview = preview;
			@struct.profile = profile;
			@struct.update = update;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SideSelectionState.Struct1027>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9F8 RID: 59896 RVA: 0x005B81E4 File Offset: 0x005B63E4
		public override Task ShowState()
		{
			SideSelectionState.Struct1029 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.sideSelectionState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SideSelectionState.Struct1029>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9F9 RID: 59897 RVA: 0x005B8228 File Offset: 0x005B6428
		public override Task HideState()
		{
			SideSelectionState.Struct1026 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.sideSelectionState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SideSelectionState.Struct1026>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9FA RID: 59898 RVA: 0x005B826C File Offset: 0x005B646C
		public override Task ChangeState(bool enabled)
		{
			SideSelectionState.Struct1025 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.sideSelectionState_0 = this;
			@struct.enabled = enabled;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SideSelectionState.Struct1025>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9FB RID: 59899 RVA: 0x005B82B8 File Offset: 0x005B64B8
		public void method_2(EPlayerSide side)
		{
			this.ProfileData.Side = side;
			foreach (SideSelectionState.SelectSideNode selectSideNode in this._selectSideNodes)
			{
				selectSideNode.SetSelected(side == selectSideNode.Preview.Side, false);
			}
			this.StateReady = true;
		}

		// Token: 0x0600E9FC RID: 59900 RVA: 0x005B8330 File Offset: 0x005B6530
		public void method_3(bool active)
		{
			foreach (SideSelectionState.SelectSideNode selectSideNode in this._selectSideNodes)
			{
				selectSideNode.Preview.Selectable = active;
			}
		}

		// Token: 0x0600E9FD RID: 59901 RVA: 0x00214517 File Offset: 0x00212717
		public bool method_4(EPlayerSide side)
		{
			return this.ProfileData.HasSide && this.ProfileData.Side == side;
		}

		// Token: 0x0600E9FE RID: 59902 RVA: 0x005B8388 File Offset: 0x005B6588
		public override void Close()
		{
			if (this.ProfileData != null)
			{
				foreach (SideSelectionState.SelectSideNode selectSideNode in this._selectSideNodes)
				{
					selectSideNode.SetSelected(this.method_4(selectSideNode.Side), true);
				}
			}
			base.Close();
		}

		// Token: 0x0600EA00 RID: 59904 RVA: 0x0021453E File Offset: 0x0021273E
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_5()
		{
			return base.ShowState();
		}

		// Token: 0x0600EA01 RID: 59905 RVA: 0x00214546 File Offset: 0x00212746
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_6()
		{
			return base.HideState();
		}

		// Token: 0x0600EA02 RID: 59906 RVA: 0x0021454E File Offset: 0x0021274E
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_7(bool enabled)
		{
			return base.ChangeState(enabled);
		}

		// Token: 0x0400B17A RID: 45434
		[SerializeField]
		public CanvasGroup _descriptionCanvasGroup;

		// Token: 0x0400B17B RID: 45435
		[SerializeField]
		public Color _selectedIconColor;

		// Token: 0x0400B17C RID: 45436
		[SerializeField]
		public Color _deselectedIconColor;

		// Token: 0x0400B17D RID: 45437
		[SerializeField]
		public List<SideSelectionState.SelectSideNode> _selectSideNodes;

		// Token: 0x0400B17E RID: 45438
		[NonSerialized]
		public GClass2305.GClass2307 ProfileData;

		// Token: 0x0400B17F RID: 45439
		[NonSerialized]
		public Dictionary<EPlayerSide, Profile> Profiles;

		// Token: 0x0400B180 RID: 45440
		[NonSerialized]
		public SonicInfoClass MaterialChanger;

		// Token: 0x0400B181 RID: 45441
		[NonSerialized]
		public Task PrepareTask;

		// Token: 0x02003429 RID: 13353
		[Serializable]
		public class SelectSideNode
		{
			// Token: 0x170033E1 RID: 13281
			// (get) Token: 0x06014AE5 RID: 84709 RVA: 0x0025878B File Offset: 0x0025698B
			public PlayerProfilePreview Preview
			{
				get
				{
					return this._preview;
				}
			}

			// Token: 0x170033E2 RID: 13282
			// (get) Token: 0x06014AE6 RID: 84710 RVA: 0x00258793 File Offset: 0x00256993
			public EPlayerSide Side
			{
				get
				{
					return this.Preview.Side;
				}
			}

			// Token: 0x06014AE7 RID: 84711 RVA: 0x002587A0 File Offset: 0x002569A0
			public void Init(Color iconAOnColor, Color iconOffColor, float selectionTime, float translationTime)
			{
				this.IconAOnColor = iconAOnColor;
				this.IconOffColor = iconOffColor;
				this.SelectAnimationTime = selectionTime;
				this.TranslationAnimationTime = translationTime;
			}

			// Token: 0x06014AE8 RID: 84712 RVA: 0x006F843C File Offset: 0x006F663C
			public void SetSelected(bool selected, bool immediate)
			{
				this._preview.SetLightStatus(selected);
				PlayerProfilePreview.ECameraViewType viewType = selected ? PlayerProfilePreview.ECameraViewType.HalfBody : PlayerProfilePreview.ECameraViewType.FullBody;
				Color color = selected ? this.IconAOnColor : this.IconOffColor;
				this._preview.ChangeCameraPosition(viewType, immediate ? 0f : this.SelectAnimationTime).HandleExceptions();
				this._preview.PlayerModelView.ModelPlayerPoser.OnRandomizeAnimation();
				this._description.SetActive(selected);
				this._icon.DOKill(false);
				if (immediate)
				{
					this._icon.color = color;
					return;
				}
				this._icon.DOColor(color, this.SelectAnimationTime);
			}

			// Token: 0x06014AE9 RID: 84713 RVA: 0x006F84E4 File Offset: 0x006F66E4
			public void SetVisibility(bool visible, bool immediate)
			{
				float duration = immediate ? this.TranslationAnimationTime : 0f;
				this._preview.SetVisibility(visible, duration);
				this._preview.SetGodLightStatus(false, duration);
			}

			// Token: 0x040115C5 RID: 71109
			[SerializeField]
			public Image _icon;

			// Token: 0x040115C6 RID: 71110
			[SerializeField]
			public PlayerProfilePreview _preview;

			// Token: 0x040115C7 RID: 71111
			[SerializeField]
			public GameObject _description;

			// Token: 0x040115C8 RID: 71112
			[NonSerialized]
			public Color IconAOnColor;

			// Token: 0x040115C9 RID: 71113
			[NonSerialized]
			public Color IconOffColor;

			// Token: 0x040115CA RID: 71114
			[NonSerialized]
			public float SelectAnimationTime;

			// Token: 0x040115CB RID: 71115
			[NonSerialized]
			public float TranslationAnimationTime;
		}
	}
}
