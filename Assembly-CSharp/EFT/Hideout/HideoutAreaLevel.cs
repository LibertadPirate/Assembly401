using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013A9 RID: 5033
	public class HideoutAreaLevel : SerializedMonoBehaviour
	{
		// Token: 0x170017BA RID: 6074
		// (get) Token: 0x0600A0D3 RID: 41171 RVA: 0x001E2F74 File Offset: 0x001E1174
		// (set) Token: 0x0600A0D4 RID: 41172 RVA: 0x001E2F7C File Offset: 0x001E117C
		[SerializeField]
		public Dictionary<string, StashItemModelSpawnPoint> StashObjectsSpawnPoints { get; set; } = new Dictionary<string, StashItemModelSpawnPoint>();

		// Token: 0x170017BB RID: 6075
		// (get) Token: 0x0600A0D5 RID: 41173 RVA: 0x001E2F85 File Offset: 0x001E1185
		public bool CanSetProducedItemsOnPlace
		{
			get
			{
				Transform[] producedObjectsSpawnPoints = this._producedObjectsSpawnPoints;
				return producedObjectsSpawnPoints != null && producedObjectsSpawnPoints.Length != 0;
			}
		}

		// Token: 0x170017BC RID: 6076
		// (get) Token: 0x0600A0D6 RID: 41174 RVA: 0x001E2F97 File Offset: 0x001E1197
		public Dictionary<ELightingLevel, LightLevel> LightingLevels
		{
			get
			{
				return this._lightingLevels;
			}
		}

		// Token: 0x170017BD RID: 6077
		// (get) Token: 0x0600A0D7 RID: 41175 RVA: 0x001E2F9F File Offset: 0x001E119F
		public AreaLevelAudio AudioAmbiance
		{
			get
			{
				return this._audioAmbiance;
			}
		}

		// Token: 0x170017BE RID: 6078
		// (get) Token: 0x0600A0D8 RID: 41176 RVA: 0x001E2FA7 File Offset: 0x001E11A7
		// (set) Token: 0x0600A0D9 RID: 41177 RVA: 0x001E2FC9 File Offset: 0x001E11C9
		public Transform HighlightTransform
		{
			get
			{
				if (this._highlightTransform == null)
				{
					this._highlightTransform = base.transform;
				}
				return this._highlightTransform;
			}
			set
			{
				this._highlightTransform = value;
			}
		}

		// Token: 0x170017BF RID: 6079
		// (get) Token: 0x0600A0DA RID: 41178 RVA: 0x001E2FD2 File Offset: 0x001E11D2
		public RelatedSounds Sounds
		{
			get
			{
				return this.stage_0.Sounds;
			}
		}

		// Token: 0x0600A0DB RID: 41179 RVA: 0x001E2FDF File Offset: 0x001E11DF
		public void Init(Stage stage, EAreaType areaType)
		{
			this.stage_0 = stage;
			this.eareaType_0 = areaType;
			this.AudioAmbiance.Init(this.stage_0.Sounds, ELightStatus.None, EAreaStatus.NotSet);
			this._garbageController.Init(base.transform);
		}

		// Token: 0x0600A0DC RID: 41180 RVA: 0x004E2644 File Offset: 0x004E0844
		public void Enable(bool immediate)
		{
			base.gameObject.SetActive(true);
			this._immediateEnable.SmartEnable();
			this.HighlightTransform.gameObject.SetActive(true);
			foreach (object obj in this.HighlightTransform)
			{
				Transform transform = (Transform)obj;
				transform.gameObject.SetActive(true);
				if (!immediate)
				{
					this.method_0(transform).HandleExceptions();
				}
			}
		}

		// Token: 0x0600A0DD RID: 41181 RVA: 0x004E26DC File Offset: 0x004E08DC
		public Task method_0(Transform arg)
		{
			HideoutAreaLevel.Struct618 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutAreaLevel_0 = this;
			@struct.arg = arg;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutAreaLevel.Struct618>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A0DE RID: 41182 RVA: 0x004E2728 File Offset: 0x004E0928
		public void SetAvailableLightingLevels(IReadOnlyCollection<ELightingLevel> availableLevels)
		{
			this.ireadOnlyCollection_0 = availableLevels;
			foreach (KeyValuePair<ELightingLevel, LightLevel> keyValuePair in this._lightingLevels)
			{
				ELightingLevel elightingLevel;
				LightLevel lightLevel;
				keyValuePair.Deconstruct(out elightingLevel, out lightLevel);
				ELightingLevel value = elightingLevel;
				LightLevel lightLevel2 = lightLevel;
				if (lightLevel2 != null && !this.ireadOnlyCollection_0.Contains(value))
				{
					lightLevel2.gameObject.SetActive(false);
				}
			}
			foreach (KeyValuePair<ELightingLevel, LightLevel> keyValuePair in this._lightingLevels)
			{
				ELightingLevel elightingLevel;
				LightLevel lightLevel;
				keyValuePair.Deconstruct(out elightingLevel, out lightLevel);
				ELightingLevel value2 = elightingLevel;
				LightLevel lightLevel3 = lightLevel;
				if (lightLevel3 != null && this.ireadOnlyCollection_0.Contains(value2))
				{
					lightLevel3.gameObject.SetActive(true);
				}
			}
		}

		// Token: 0x0600A0DF RID: 41183 RVA: 0x004E2828 File Offset: 0x004E0A28
		public void SetLightLevel(ELightingLevel level)
		{
			if (!this.ireadOnlyCollection_0.Contains(level))
			{
				HideoutClass.Class404.Instance.LogError(string.Format("Attempt to set unavailable lighting level \"{0}\". Available levels: {1}", level, this.ireadOnlyCollection_0), Array.Empty<object>());
				return;
			}
			try
			{
				LightLevel x;
				if (!this._lightingLevels.TryGetValue(level, out x) || x == null)
				{
					level = ELightingLevel.Off;
				}
				foreach (KeyValuePair<ELightingLevel, LightLevel> keyValuePair in this._lightingLevels)
				{
					ELightingLevel elightingLevel;
					LightLevel lightLevel;
					keyValuePair.Deconstruct(out elightingLevel, out lightLevel);
					ELightingLevel elightingLevel2 = elightingLevel;
					LightLevel lightLevel2 = lightLevel;
					if (lightLevel2 != null && elightingLevel2 != level)
					{
						lightLevel2.Enabled = false;
					}
				}
				foreach (KeyValuePair<ELightingLevel, LightLevel> keyValuePair in this._lightingLevels)
				{
					ELightingLevel elightingLevel;
					LightLevel lightLevel;
					keyValuePair.Deconstruct(out elightingLevel, out lightLevel);
					ELightingLevel elightingLevel3 = elightingLevel;
					LightLevel lightLevel3 = lightLevel;
					if (lightLevel3 != null && elightingLevel3 == level)
					{
						lightLevel3.Enabled = true;
					}
				}
			}
			catch (NullReferenceException value)
			{
				Debug.LogError(string.Format("NRE at SetLightLevel() of hideout area! AreaType: {0}; AreaLevel: {1}; LightLevel: {2};", this.eareaType_0, this.stage_0.Level, level));
				Console.WriteLine(value);
				throw;
			}
		}

		// Token: 0x0600A0E0 RID: 41184 RVA: 0x004E299C File Offset: 0x004E0B9C
		public void SetItemsOnPlace(IEnumerable<GameObject> dynamicObjects)
		{
			this.list_0.Clear();
			if (dynamicObjects != null && this._producedObjectsSpawnPoints != null && this._producedObjectsSpawnPoints.Length != 0)
			{
				int num = 0;
				foreach (GameObject gameObject in dynamicObjects)
				{
					Transform transform = this._producedObjectsSpawnPoints[num % this._producedObjectsSpawnPoints.Length];
					gameObject.transform.SetPositionAndRotation(transform.position, transform.rotation);
					num++;
				}
				return;
			}
		}

		// Token: 0x0600A0E1 RID: 41185 RVA: 0x001E3018 File Offset: 0x001E1218
		public void UpdateGarbage(Dictionary<EHideoutCustomizationType, GClass3679> installedItems)
		{
			this._garbageController.UpdateGarbageVisibility(installedItems);
		}

		// Token: 0x0600A0E2 RID: 41186 RVA: 0x001E3026 File Offset: 0x001E1226
		public void Disable()
		{
			this.AudioAmbiance.Pause();
			this._immediateEnable.SmartDisable();
			this.HighlightTransform.gameObject.SmartDisable();
			this.list_0.Clear();
			base.gameObject.SetActive(false);
		}

		// Token: 0x04008336 RID: 33590
		[SerializeField]
		private Dictionary<ELightingLevel, LightLevel> _lightingLevels = new Dictionary<ELightingLevel, LightLevel>();

		// Token: 0x04008337 RID: 33591
		[SerializeField]
		private AreaLevelAudio _audioAmbiance;

		// Token: 0x04008338 RID: 33592
		[SerializeField]
		private ParticleSystem _constructionParticlesTemplate;

		// Token: 0x04008339 RID: 33593
		[SerializeField]
		private GameObject _immediateEnable;

		// Token: 0x0400833A RID: 33594
		[SerializeField]
		private Transform _highlightTransform;

		// Token: 0x0400833B RID: 33595
		[SerializeField]
		private Transform[] _producedObjectsSpawnPoints;

		// Token: 0x0400833C RID: 33596
		[SerializeField]
		private HideoutAreaLevel.GarbageController _garbageController;

		// Token: 0x0400833D RID: 33597
		[CompilerGenerated]
		private Dictionary<string, StashItemModelSpawnPoint> dictionary_0;

		// Token: 0x0400833E RID: 33598
		private Stage stage_0;

		// Token: 0x0400833F RID: 33599
		private List<GameObject> list_0 = new List<GameObject>();

		// Token: 0x04008340 RID: 33600
		private IReadOnlyCollection<ELightingLevel> ireadOnlyCollection_0 = new ELightingLevel[1];

		// Token: 0x04008341 RID: 33601
		private EAreaType eareaType_0;

		// Token: 0x02002D4E RID: 11598
		[Serializable]
		public class GarbageController
		{
			// Token: 0x0601333E RID: 78654 RVA: 0x006B94BC File Offset: 0x006B76BC
			public void Init(Transform parent)
			{
				Transform transform = parent.Find("garbage");
				if (transform != null)
				{
					this._floorGarbage = transform.Find("Floor");
					this._wallGarbage = transform.Find("Wall");
				}
			}

			// Token: 0x0601333F RID: 78655 RVA: 0x006B9500 File Offset: 0x006B7700
			public void UpdateGarbageVisibility(Dictionary<EHideoutCustomizationType, GClass3679> installedItems)
			{
				foreach (KeyValuePair<EHideoutCustomizationType, GClass3679> keyValuePair in installedItems)
				{
					EHideoutCustomizationType ehideoutCustomizationType;
					GClass3679 gclass;
					keyValuePair.Deconstruct(out ehideoutCustomizationType, out gclass);
					EHideoutCustomizationType ehideoutCustomizationType2 = ehideoutCustomizationType;
					GClass3679 gclass2 = gclass;
					if (ehideoutCustomizationType2 != EHideoutCustomizationType.Floor)
					{
						if (ehideoutCustomizationType2 == EHideoutCustomizationType.Wall)
						{
							if (this._wallGarbage != null)
							{
								this._wallGarbage.gameObject.SetActive(!gclass2.HideGarbage);
							}
						}
					}
					else if (this._floorGarbage != null)
					{
						this._floorGarbage.gameObject.SetActive(!gclass2.HideGarbage);
					}
				}
			}

			// Token: 0x0400FD43 RID: 64835
			[SerializeField]
			public Transform _floorGarbage;

			// Token: 0x0400FD44 RID: 64836
			[SerializeField]
			public Transform _wallGarbage;
		}
	}
}
