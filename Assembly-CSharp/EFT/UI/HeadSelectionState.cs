using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Arena.UI;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DCB RID: 7627
	[Serializable]
	public class HeadSelectionState : GClass3745
	{
		// Token: 0x140003C6 RID: 966
		// (add) Token: 0x0600E9C9 RID: 59849 RVA: 0x005B7788 File Offset: 0x005B5988
		// (remove) Token: 0x0600E9CA RID: 59850 RVA: 0x005B77C0 File Offset: 0x005B59C0
		public event Action<string> OnNicknameValueChanged;

		// Token: 0x140003C7 RID: 967
		// (add) Token: 0x0600E9CB RID: 59851 RVA: 0x005B77F8 File Offset: 0x005B59F8
		// (remove) Token: 0x0600E9CC RID: 59852 RVA: 0x005B7830 File Offset: 0x005B5A30
		public event Action<string> OnNicknameSubmited;

		// Token: 0x1700281C RID: 10268
		// (get) Token: 0x0600E9CD RID: 59853 RVA: 0x0021432D File Offset: 0x0021252D
		public override float TransitionDuration
		{
			get
			{
				return 0.4f;
			}
		}

		// Token: 0x0600E9CE RID: 59854 RVA: 0x005B7868 File Offset: 0x005B5A68
		public void Init(GClass2305.GClass2307 profileData, Dictionary<EPlayerSide, Profile> profiles, SonicInfoClass materialChanger, string reservedNickname)
		{
			this.CompositeDisposableClass.Dispose();
			this.PreviewProfiles = profiles;
			this.ProfileData = profileData;
			this.MaterialChanger = materialChanger;
			this._nicknameField.Init(reservedNickname);
			this._nicknameField.OnValueChanged += this.method_10;
			this._nicknameField.OnNicknameSubmited += this.method_11;
			this._preview.ChangeCameraPosition(PlayerProfilePreview.ECameraViewType.Head);
			this.NicknameForceSubmit();
			this.CompositeDisposableClass.SubscribeEvent<int>(this._voiceSelector.OnValueChanged, new Action<int>(this.method_9));
		}

		// Token: 0x0600E9CF RID: 59855 RVA: 0x005B7904 File Offset: 0x005B5B04
		public override Task ShowState()
		{
			HeadSelectionState.Struct1023 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.headSelectionState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HeadSelectionState.Struct1023>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9D0 RID: 59856 RVA: 0x005B7948 File Offset: 0x005B5B48
		public override Task HideState()
		{
			this._preview.DragTrigger.onDrag -= this.method_6;
			this._preview.RotationEnabled = false;
			this._voiceSelector.Close();
			this._faceCardsViewPort.gameObject.SetActive(false);
			this._voiceSelector.enabled = false;
			this.method_12(false, null);
			base.CanvasGroup_0.gameObject.SetActive(false);
			this._preview.SetVisibility(false, 0f);
			return Task.CompletedTask;
		}

		// Token: 0x0600E9D1 RID: 59857 RVA: 0x00214334 File Offset: 0x00212534
		public void NicknameError(ENicknameError error)
		{
			this._nicknameField.ValidationCallback(error);
		}

		// Token: 0x0600E9D2 RID: 59858 RVA: 0x00214342 File Offset: 0x00212542
		public void NicknameForceSubmit()
		{
			this._nicknameField.NicknameForceSubmit();
		}

		// Token: 0x0600E9D3 RID: 59859 RVA: 0x005B79DC File Offset: 0x005B5BDC
		public void method_0()
		{
			HeadSelectionState.Class2807 @class = new HeadSelectionState.Class2807();
			@class.slotViews = this._preview.PlayerModelView.PlayerBody.SlotViews;
			foreach (GameObject gameObject in this.HiddenSlots.Where(new Func<EquipmentSlot, bool>(@class.method_0)).Select(new Func<EquipmentSlot, GameObject>(@class.method_1)).Where(new Func<GameObject, bool>(HeadSelectionState.Class2806.class2806_0.method_0)))
			{
				gameObject.SetActive(false);
			}
		}

		// Token: 0x0600E9D4 RID: 59860 RVA: 0x005B7A90 File Offset: 0x005B5C90
		public void method_1()
		{
			CustomizationSolverClass instance = Singleton<CustomizationSolverClass>.Instance;
			this.HeadTemplates = new List<KeyValuePair<MongoID, GClass3678>>();
			this.VoiceTemplates = new List<KeyValuePair<MongoID, GClass3681>>();
			foreach (GClass3678 gclass in instance.GetAvailableHeads(this._preview.Side))
			{
				this.HeadTemplates.Add(new KeyValuePair<MongoID, GClass3678>(gclass.Id, gclass));
			}
			foreach (GClass3681 gclass2 in instance.GetAvailableVoices(this._preview.Side))
			{
				this.VoiceTemplates.Add(new KeyValuePair<MongoID, GClass3681>(gclass2.Id, gclass2));
			}
			this.Voices.Clear();
			this.method_3();
			this.method_4();
		}

		// Token: 0x0600E9D5 RID: 59861 RVA: 0x005B7B88 File Offset: 0x005B5D88
		public Task method_2()
		{
			HeadSelectionState.Struct1024 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.headSelectionState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HeadSelectionState.Struct1024>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9D6 RID: 59862 RVA: 0x005B7BCC File Offset: 0x005B5DCC
		public void method_3()
		{
			MongoID mongoID = this.PreviewProfile.Customization[EBodyModelPart.Head];
			int num = 0;
			while (num < this.HeadTemplates.Count && !(this.HeadTemplates[num].Key == mongoID))
			{
				num++;
			}
			int num2 = Mathf.Max(this.HeadTemplates.Count, this.FaceCards.Count);
			this.SelectedHeadIndex = num;
			this.ProfileData.HeadId = mongoID;
			InventoryEquipment inventoryEquipment = this.PreviewProfile.Inventory.Equipment.CloneVisibleItem<InventoryEquipment>();
			foreach (EquipmentSlot slotName in this.HiddenSlots)
			{
				inventoryEquipment.GetSlot(slotName).RemoveItemWithoutRestrictions();
			}
			for (int i = 0; i < num2; i++)
			{
				if (i >= this.HeadTemplates.Count)
				{
					this.FaceCards[i].gameObject.SetActive(false);
				}
				else
				{
					if (i >= this.FaceCards.Count)
					{
						this.FaceCards.Add(UnityEngine.Object.Instantiate<FaceCardView>(this._faceCardPrefab, this._faceCardsViewPort));
					}
					GClass2197 gclass = new GClass2197(this.PreviewProfile.Customization);
					gclass[EBodyModelPart.Head] = this.HeadTemplates[i].Key;
					this.FaceCards[i].Init(this.HeadTemplates[i].Value.NameLocalizationKey.Localized(null), inventoryEquipment, gclass, this._faceCardToggleGroup, i, new Action<int>(this.method_7), num == i);
					this.FaceCards[i].gameObject.SetActive(true);
				}
			}
		}

		// Token: 0x0600E9D7 RID: 59863 RVA: 0x005B7DBC File Offset: 0x005B5FBC
		public void method_4()
		{
			this.SelectedVoiceIndex = 0;
			this._voiceSelector.UpdateValue(this.SelectedVoiceIndex, false, null, null);
			this._voiceSelector.Show(new Func<IEnumerable<string>>(this.method_14), null);
			this.ProfileData.VoiceId = this.VoiceTemplates[this.SelectedVoiceIndex].Key;
		}

		// Token: 0x0600E9D8 RID: 59864 RVA: 0x005B7E38 File Offset: 0x005B6038
		public Task method_5(int selectedIndex)
		{
			HeadSelectionState.Struct1022 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.headSelectionState_0 = this;
			@struct.selectedIndex = selectedIndex;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HeadSelectionState.Struct1022>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9D9 RID: 59865 RVA: 0x0021434F File Offset: 0x0021254F
		public void method_6(PointerEventData pointerData)
		{
			this._preview.Rotator.Rotate(-pointerData.delta.x);
		}

		// Token: 0x0600E9DA RID: 59866 RVA: 0x0021436D File Offset: 0x0021256D
		public void method_7(int selectedIndex)
		{
			this.method_8(selectedIndex, false);
		}

		// Token: 0x0600E9DB RID: 59867 RVA: 0x005B7E84 File Offset: 0x005B6084
		public void method_8(int selectedIndex, bool force)
		{
			if (selectedIndex == this.SelectedHeadIndex && !force)
			{
				return;
			}
			this.SelectedHeadIndex = selectedIndex;
			MongoID key = this.HeadTemplates[this.SelectedHeadIndex].Key;
			this.PreviewProfile.Customization[EBodyModelPart.Head] = key;
			this.ProfileData.HeadId = key;
			this.method_2().HandleExceptions();
		}

		// Token: 0x0600E9DC RID: 59868 RVA: 0x00214377 File Offset: 0x00212577
		public void method_9(int selectedIndex)
		{
			this.SelectedVoiceIndex = selectedIndex;
			this.method_5(selectedIndex).HandleExceptions();
		}

		// Token: 0x0600E9DD RID: 59869 RVA: 0x0021438C File Offset: 0x0021258C
		public void method_10(string nickname)
		{
			Action<string> onNicknameValueChanged = this.OnNicknameValueChanged;
			if (onNicknameValueChanged == null)
			{
				return;
			}
			onNicknameValueChanged(nickname);
		}

		// Token: 0x0600E9DE RID: 59870 RVA: 0x0021439F File Offset: 0x0021259F
		public void method_11(string nickname)
		{
			this.ProfileData.Nickname = nickname;
			Action<string> onNicknameSubmited = this.OnNicknameSubmited;
			if (onNicknameSubmited == null)
			{
				return;
			}
			onNicknameSubmited(nickname);
		}

		// Token: 0x0600E9DF RID: 59871 RVA: 0x005B7EF0 File Offset: 0x005B60F0
		public void method_12(bool active, EPlayerSide? side = null)
		{
			this._bearIcon.gameObject.SetActive(active && side != null && side.GetValueOrDefault() == EPlayerSide.Bear);
			this._usecIcon.gameObject.SetActive(active && side != null && side.GetValueOrDefault() == EPlayerSide.Usec);
		}

		// Token: 0x0600E9E0 RID: 59872 RVA: 0x005B7F58 File Offset: 0x005B6158
		public override void Close()
		{
			base.Close();
			if (this._nicknameField != null)
			{
				this._nicknameField.OnValueChanged -= this.method_10;
				this._nicknameField.OnNicknameSubmited -= this.method_11;
			}
			if (this._preview != null)
			{
				this._preview.DragTrigger.onDrag -= this.method_6;
				this._preview.PlayerModelView.LoadingCompletedEvent -= this.method_0;
				this._preview.gameObject.SetActive(false);
			}
			this.method_12(false, null);
			this._faceCardsViewPort.gameObject.SetActive(false);
			this._voiceSelector.Close();
		}

		// Token: 0x0600E9E2 RID: 59874 RVA: 0x002143BE File Offset: 0x002125BE
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_13()
		{
			return base.ShowState();
		}

		// Token: 0x0600E9E3 RID: 59875 RVA: 0x002143C6 File Offset: 0x002125C6
		[CompilerGenerated]
		public IEnumerable<string> method_14()
		{
			return this.VoiceTemplates.Select(new Func<KeyValuePair<MongoID, GClass3681>, string>(HeadSelectionState.Class2806.class2806_0.method_1)).ToArray<string>();
		}

		// Token: 0x0400B165 RID: 45413
		[SerializeField]
		public DropDownBox _voiceSelector;

		// Token: 0x0400B166 RID: 45414
		[Space]
		[SerializeField]
		public FaceCardView _faceCardPrefab;

		// Token: 0x0400B167 RID: 45415
		[SerializeField]
		public Transform _faceCardsViewPort;

		// Token: 0x0400B168 RID: 45416
		[SerializeField]
		public ToggleGroup _faceCardToggleGroup;

		// Token: 0x0400B169 RID: 45417
		[SerializeField]
		public PlayerProfilePreview _preview;

		// Token: 0x0400B16A RID: 45418
		[Space]
		[SerializeField]
		public NicknameField _nicknameField;

		// Token: 0x0400B16B RID: 45419
		[Space]
		[SerializeField]
		public Image _bearIcon;

		// Token: 0x0400B16C RID: 45420
		[SerializeField]
		public Image _usecIcon;

		// Token: 0x0400B16D RID: 45421
		[NonSerialized]
		public List<EquipmentSlot> HiddenSlots = new List<EquipmentSlot>
		{
			EquipmentSlot.Earpiece,
			EquipmentSlot.Eyewear,
			EquipmentSlot.FaceCover,
			EquipmentSlot.Headwear
		};

		// Token: 0x0400B16E RID: 45422
		[NonSerialized]
		public Profile PreviewProfile;

		// Token: 0x0400B16F RID: 45423
		[NonSerialized]
		public Dictionary<EPlayerSide, Profile> PreviewProfiles = new Dictionary<EPlayerSide, Profile>();

		// Token: 0x0400B170 RID: 45424
		[NonSerialized]
		public GClass2305.GClass2307 ProfileData;

		// Token: 0x0400B171 RID: 45425
		[NonSerialized]
		public List<FaceCardView> FaceCards = new List<FaceCardView>();

		// Token: 0x0400B172 RID: 45426
		[NonSerialized]
		public List<KeyValuePair<MongoID, GClass3678>> HeadTemplates;

		// Token: 0x0400B173 RID: 45427
		[NonSerialized]
		public SonicInfoClass MaterialChanger;

		// Token: 0x0400B174 RID: 45428
		[NonSerialized]
		public List<KeyValuePair<MongoID, GClass3681>> VoiceTemplates;

		// Token: 0x0400B175 RID: 45429
		[NonSerialized]
		public Dictionary<int, TagBank> Voices = new Dictionary<int, TagBank>();

		// Token: 0x0400B176 RID: 45430
		[NonSerialized]
		public int SelectedHeadIndex;

		// Token: 0x0400B177 RID: 45431
		[NonSerialized]
		public int SelectedVoiceIndex;

		// Token: 0x02003423 RID: 13347
		[CompilerGenerated]
		[Serializable]
		public class Class2806
		{
			// Token: 0x06014AD8 RID: 84696 RVA: 0x002586EB File Offset: 0x002568EB
			public bool method_0(GameObject model)
			{
				return model != null;
			}

			// Token: 0x06014AD9 RID: 84697 RVA: 0x002586F4 File Offset: 0x002568F4
			public string method_1(KeyValuePair<MongoID, GClass3681> x)
			{
				return x.Value.NameLocalizationKey.Localized(null);
			}

			// Token: 0x040115B1 RID: 71089
			public static readonly HeadSelectionState.Class2806 class2806_0 = new HeadSelectionState.Class2806();

			// Token: 0x040115B2 RID: 71090
			public static Func<GameObject, bool> func_0;

			// Token: 0x040115B3 RID: 71091
			public static Func<KeyValuePair<MongoID, GClass3681>, string> func_1;
		}

		// Token: 0x02003424 RID: 13348
		[CompilerGenerated]
		public class Class2807
		{
			// Token: 0x06014ADB RID: 84699 RVA: 0x00258710 File Offset: 0x00256910
			public bool method_0(EquipmentSlot slotType)
			{
				return this.slotViews.ContainsKey(slotType);
			}

			// Token: 0x06014ADC RID: 84700 RVA: 0x0025871E File Offset: 0x0025691E
			public GameObject method_1(EquipmentSlot slotType)
			{
				return this.slotViews.GetByKey(slotType).ParentedModel.Value;
			}

			// Token: 0x040115B4 RID: 71092
			public GClass818<EquipmentSlot, PlayerBody.EquipmentSlotClass> slotViews;
		}
	}
}
