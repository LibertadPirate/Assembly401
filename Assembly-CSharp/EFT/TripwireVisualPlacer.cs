using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.CameraControl;
using EFT.Communications;
using EFT.PrefabSettings;
using EFT.SynchronizableObjects;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012D1 RID: 4817
	public class TripwireVisualPlacer : MonoBehaviour
	{
		// Token: 0x17001718 RID: 5912
		// (get) Token: 0x06009BB1 RID: 39857 RVA: 0x001DF508 File Offset: 0x001DD708
		public static LayerMask LayerMask_0
		{
			get
			{
				return LayerMaskClass.TripwireCheckLayerMask | 1 << LayerMaskClass.DeadbodyLayer;
			}
		}

		// Token: 0x17001719 RID: 5913
		// (get) Token: 0x06009BB2 RID: 39858 RVA: 0x001DF524 File Offset: 0x001DD724
		// (set) Token: 0x06009BB3 RID: 39859 RVA: 0x001DF52C File Offset: 0x001DD72C
		public bool Boolean_0 { get; set; }

		// Token: 0x1700171A RID: 5914
		// (get) Token: 0x06009BB4 RID: 39860 RVA: 0x001DF535 File Offset: 0x001DD735
		// (set) Token: 0x06009BB5 RID: 39861 RVA: 0x001DF53D File Offset: 0x001DD73D
		public ETripwirePlanState TripwirePlanState { get; set; }

		// Token: 0x1700171B RID: 5915
		// (get) Token: 0x06009BB6 RID: 39862 RVA: 0x001DF546 File Offset: 0x001DD746
		// (set) Token: 0x06009BB7 RID: 39863 RVA: 0x001DF54E File Offset: 0x001DD74E
		public bool PlantEnabled { get; set; }

		// Token: 0x1700171C RID: 5916
		// (get) Token: 0x06009BB8 RID: 39864 RVA: 0x001DF557 File Offset: 0x001DD757
		// (set) Token: 0x06009BB9 RID: 39865 RVA: 0x001DF55F File Offset: 0x001DD75F
		public Vector3 FirstPlantPosition { get; set; }

		// Token: 0x1700171D RID: 5917
		// (get) Token: 0x06009BBA RID: 39866 RVA: 0x001DF568 File Offset: 0x001DD768
		// (set) Token: 0x06009BBB RID: 39867 RVA: 0x001DF570 File Offset: 0x001DD770
		public Vector3 SecondPlantPosition { get; set; }

		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x06009BBC RID: 39868 RVA: 0x001DF579 File Offset: 0x001DD779
		public BackendConfigSettingsClass.TripwiresGlobalSettings TripwiresGlobalSettings_0
		{
			get
			{
				BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
				BackendConfigSettingsClass.TripwiresGlobalSettings result;
				if (instance != null)
				{
					if ((result = instance.TripwiresSettings) != null)
					{
						return result;
					}
				}
				result = new BackendConfigSettingsClass.TripwiresGlobalSettings();
				return result;
			}
		}

		// Token: 0x06009BBD RID: 39869 RVA: 0x004D2B60 File Offset: 0x004D0D60
		public void Init(ThrowWeapItemClass grenade)
		{
			GrenadePrefab component = Singleton<PoolManagerClass>.Instance.CreateItem(grenade, ECameraType.Default, null, false).GetComponent<GrenadePrefab>();
			this._line.Initialize(true);
			this.tripwireVisual_0 = UnityEngine.Object.Instantiate<TripwireVisual>(component.TripwireItself, this._secondTripwire.transform, false);
			this.transform_0 = this.tripwireVisual_0.PivotPosition;
			this.previewMaterialSetter_0 = this._secondTripwire.AddComponent<PreviewMaterialSetter>();
			this.float_5 = this.TripwiresGlobalSettings_0.MaxPreviewLength * this.TripwiresGlobalSettings_0.MaxPreviewLength;
			this.float_6 = 0.09f;
			this.float_9 = 1.0000001E-06f;
			this.float_7 = this.TripwiresGlobalSettings_0.MaxLength * this.TripwiresGlobalSettings_0.MaxLength;
			this.float_8 = this.TripwiresGlobalSettings_0.MinLength * this.TripwiresGlobalSettings_0.MinLength;
			this.double_0 = this.TripwiresGlobalSettings_0.MaxTripwireToPlayerDistance * this.TripwiresGlobalSettings_0.MaxTripwireToPlayerDistance;
			this.PlantEnabled = true;
		}

		// Token: 0x06009BBE RID: 39870 RVA: 0x004D2C60 File Offset: 0x004D0E60
		public void InitFirstPoint(Ray interactionOrigin)
		{
			this.TripwirePlanState = ETripwirePlanState.FirstPlant;
			this.PlantEnabled = true;
			this.gameObject_0 = this._firstTripwire;
			this._firstTripwire.transform.position = this.method_1(interactionOrigin);
			this.gameObject_0.SetActive(true);
			this._line.gameObject.SetActive(false);
			this._secondTripwire.gameObject.SetActive(false);
		}

		// Token: 0x06009BBF RID: 39871 RVA: 0x004D2CCC File Offset: 0x004D0ECC
		public void InitSecondPoint()
		{
			if (!this.Boolean_0)
			{
				return;
			}
			this.FirstPlantPosition = this.gameObject_0.transform.position;
			this.TripwirePlanState = ETripwirePlanState.SecondPlant;
			this.gameObject_0 = this._secondTripwire;
			this._secondTripwire.gameObject.SetActive(true);
			this._secondTripwire.transform.position = this.FirstPlantPosition;
			this._line.gameObject.SetActive(true);
		}

		// Token: 0x06009BC0 RID: 39872 RVA: 0x004D2D44 File Offset: 0x004D0F44
		public void ClearPlanting()
		{
			this.TripwirePlanState = ETripwirePlanState.None;
			this._firstTripwire.gameObject.SetActive(false);
			this._secondTripwire.gameObject.SetActive(false);
			this._line.gameObject.SetActive(false);
			if (this.previewMaterialSetter_0 != null)
			{
				UnityEngine.Object.Destroy(this.previewMaterialSetter_0);
				this.previewMaterialSetter_0 = null;
			}
			if (this.tripwireVisual_0 != null)
			{
				UnityEngine.Object.Destroy(this.tripwireVisual_0.gameObject);
				this.tripwireVisual_0 = null;
			}
			this.gameObject_0 = null;
			this.PlantEnabled = false;
		}

		// Token: 0x06009BC1 RID: 39873 RVA: 0x004D2DE0 File Offset: 0x004D0FE0
		public bool CanStartPlanting()
		{
			if (this.TripwirePlanState != ETripwirePlanState.SecondPlant)
			{
				Debug.LogError("TripwireVisualPlacer: StartPlanting can be called only in SecondPlant state");
				return false;
			}
			if (!this.Boolean_0)
			{
				if (!this.bool_2)
				{
					NotificationManagerClass.DisplaySingletonWarningNotification("Tripwire/PlantUnavailable/Height".Localized(null), ENotificationDurationType.Default);
					return false;
				}
				NotificationManagerClass.DisplaySingletonWarningNotification("Tripwire/PlantUnavailable".Localized(null), ENotificationDurationType.Default);
				return false;
			}
			else
			{
				if (!TripwireSynchronizableObject.ValidateTripwirePosition(this.vector3_0, this.FirstPlantPosition, this.SecondPlantPosition, true, true, false))
				{
					Debug.LogError("Tripwire validation failed! Possible hack!");
					return false;
				}
				this.TripwirePlanState = ETripwirePlanState.Planned;
				return true;
			}
		}

		// Token: 0x06009BC2 RID: 39874 RVA: 0x004D2E68 File Offset: 0x004D1068
		public void method_0(bool available)
		{
			this._firstMaterialSetter.SetAvailable(available);
			if (!this._secondTripwire.gameObject.activeSelf)
			{
				return;
			}
			this.previewMaterialSetter_0.SetAvailable(available);
			this._line.SetColor(available ? this._validPlaceColor : this._invalidPlaceColor);
		}

		// Token: 0x06009BC3 RID: 39875 RVA: 0x004D2EBC File Offset: 0x004D10BC
		public void ProcessPlacement(Ray interactionOrigin, Vector3 rootPosition)
		{
			if (this.PlantEnabled && !(this.gameObject_0 == null) && this.TripwirePlanState != ETripwirePlanState.Planned && this.TripwirePlanState != ETripwirePlanState.None)
			{
				this.vector3_0 = rootPosition;
				Vector3 position = this.method_1(interactionOrigin);
				bool flag = false;
				ETripwirePlanState tripwirePlanState = this.TripwirePlanState;
				if (tripwirePlanState != ETripwirePlanState.FirstPlant)
				{
					if (tripwirePlanState == ETripwirePlanState.SecondPlant)
					{
						flag = this.method_2(rootPosition, ref position, interactionOrigin);
					}
				}
				else
				{
					flag = true;
				}
				this.gameObject_0.transform.position = position;
				bool flag2 = this.bool_0 && this.bool_4 && flag;
				if (this.int_1 < 5)
				{
					if (flag2)
					{
						this.int_1++;
					}
					else
					{
						this.int_1 = 0;
					}
				}
				bool flag3 = this.int_1 >= 5;
				bool flag4 = flag2 && flag3;
				this.method_0(flag4);
				this._line.SetPosition(this._firstTripwirePivot.position, this.transform_0.position);
				this._line.UpdateMeshIfNeeded(false);
				this.Boolean_0 = flag4;
				this.FirstPlantPosition = this._firstTripwire.transform.position;
				this.SecondPlantPosition = this._secondTripwire.transform.position;
				return;
			}
		}

		// Token: 0x06009BC4 RID: 39876 RVA: 0x004D2FF4 File Offset: 0x004D11F4
		public Vector3 method_1(Ray interactionOrigin)
		{
			RaycastHit raycastHit;
			Vector3 result;
			if (Physics.SphereCast(interactionOrigin, 0.05f, out raycastHit, 3f, TripwireVisualPlacer.LayerMask_0, QueryTriggerInteraction.Ignore))
			{
				this.raycastHit_0 = raycastHit;
				if ((double)Vector3.Dot(raycastHit.normal, Vector3.up) > this.TripwiresGlobalSettings_0.GroundDotProductTolerance)
				{
					this.bool_0 = true;
					result = raycastHit.point;
				}
				else
				{
					this.bool_0 = false;
					result = raycastHit.point + 0.05f * raycastHit.normal;
				}
				int layer = raycastHit.collider.gameObject.layer;
				if (GClass1458.Contains(TripwireVisualPlacer.LayerMask_0 & ~LayerMaskClass.TerrainLowPoly & ~LayerMaskClass.HighPolyCollider & ~LayerMaskClass.DefaultLayerMask, layer) || raycastHit.collider.isTrigger)
				{
					this.bool_0 = false;
				}
				Vector3 size = raycastHit.collider.bounds.size;
				this.bool_4 = (size.x >= 0.07f && size.z >= 0.07f);
			}
			else
			{
				this.bool_0 = false;
				result = interactionOrigin.GetPoint(3f);
			}
			return result;
		}

		// Token: 0x06009BC5 RID: 39877 RVA: 0x004D3134 File Offset: 0x004D1334
		public bool method_2(Vector3 rootPosition, ref Vector3 targetPosition, Ray interactionRay)
		{
			Vector3 vector = this.FirstPlantPosition - this._secondTripwire.transform.position;
			vector.y = 0f;
			if (vector.sqrMagnitude > 0f)
			{
				this.gameObject_0.transform.rotation = Quaternion.LookRotation(vector);
				this._firstTripwire.transform.rotation = Quaternion.LookRotation(-vector);
			}
			Vector3 a = targetPosition;
			Vector3 position = this._firstTripwire.transform.position;
			float sqrMagnitude = (a - position).sqrMagnitude;
			this.bool_1 = (sqrMagnitude < this.float_7 && sqrMagnitude > this.float_8);
			Vector3 vector2 = a - position;
			if (vector2.sqrMagnitude < this.float_9)
			{
				vector2 = Vector3.Cross(Vector3.up, interactionRay.direction).normalized * 0.3f;
				targetPosition = this._firstTripwire.transform.position + vector2;
			}
			else if (vector2.sqrMagnitude < this.float_6)
			{
				vector2 = vector2.normalized * 0.3f;
				targetPosition = this._firstTripwire.transform.position + vector2;
			}
			if (vector2.sqrMagnitude > this.float_5)
			{
				vector2 = Vector3.ClampMagnitude(vector2, this.TripwiresGlobalSettings_0.MaxPreviewLength);
				targetPosition = this._firstTripwire.transform.position + vector2;
			}
			float value = targetPosition.y - position.y;
			this.bool_2 = (Math.Abs(value) <= this.TripwiresGlobalSettings_0.MaxHeightDifference);
			Vector3 a2 = this._firstTripwire.transform.position + TripwireSynchronizableObject.VALIDATION_OFFSET;
			Vector3 a3 = this._secondTripwire.transform.position + TripwireSynchronizableObject.VALIDATION_OFFSET;
			float d = this.TripwiresGlobalSettings_0.CollisionCapsuleRadius * this.TripwiresGlobalSettings_0.CollisionCapsuleCheckCoef;
			Vector3 start = a2 + Vector3.left * d;
			Vector3 end = a3 + Vector3.left * d;
			bool flag = Physics.Linecast(start, end, out this.raycastHit_1, TripwireVisualPlacer.LayerMask_0, QueryTriggerInteraction.Ignore);
			Vector3 start2 = a2 + Vector3.right * d;
			end = a3 + Vector3.right * d;
			bool flag2 = Physics.Linecast(start2, end, out this.raycastHit_2, TripwireVisualPlacer.LayerMask_0, QueryTriggerInteraction.Ignore);
			this.bool_3 = (!flag && !flag2);
			if ((double)(targetPosition - this.FirstPlantPosition).sqrMagnitude > this.double_0)
			{
				this.InitFirstPoint(interactionRay);
				targetPosition = rootPosition;
			}
			return this.bool_1 && this.bool_2 && this.bool_3;
		}

		// Token: 0x04007DFB RID: 32251
		private const float float_0 = 0.05f;

		// Token: 0x04007DFC RID: 32252
		private const float float_1 = 3f;

		// Token: 0x04007DFD RID: 32253
		private const int int_0 = 5;

		// Token: 0x04007DFE RID: 32254
		private const float float_2 = 0.07f;

		// Token: 0x04007DFF RID: 32255
		private const float float_3 = 0.3f;

		// Token: 0x04007E00 RID: 32256
		private const float float_4 = 0.001f;

		// Token: 0x04007E01 RID: 32257
		public const string PLANT_UNAVAILABLE_MESSAGE = "Tripwire/PlantUnavailable";

		// Token: 0x04007E02 RID: 32258
		private const string string_0 = "Tripwire/PlantUnavailable/Height";

		// Token: 0x04007E03 RID: 32259
		[SerializeField]
		private GameObject _firstTripwire;

		// Token: 0x04007E04 RID: 32260
		[SerializeField]
		private GameObject _secondTripwire;

		// Token: 0x04007E05 RID: 32261
		[SerializeField]
		private Transform _firstTripwirePivot;

		// Token: 0x04007E06 RID: 32262
		[SerializeField]
		private PreviewMaterialSetter _firstMaterialSetter;

		// Token: 0x04007E07 RID: 32263
		[SerializeField]
		private TripwireProceduralMesh _line;

		// Token: 0x04007E08 RID: 32264
		[SerializeField]
		private Color _validPlaceColor = new Color(0f, 1f, 0f, 0.5f);

		// Token: 0x04007E09 RID: 32265
		[SerializeField]
		private Color _invalidPlaceColor = new Color(1f, 0f, 0f, 0.5f);

		// Token: 0x04007E0A RID: 32266
		private GameObject gameObject_0;

		// Token: 0x04007E0B RID: 32267
		private DateTime dateTime_0;

		// Token: 0x04007E0C RID: 32268
		private bool bool_0;

		// Token: 0x04007E0D RID: 32269
		private bool bool_1;

		// Token: 0x04007E0E RID: 32270
		private bool bool_2;

		// Token: 0x04007E0F RID: 32271
		private RaycastHit raycastHit_0;

		// Token: 0x04007E10 RID: 32272
		private bool bool_3;

		// Token: 0x04007E11 RID: 32273
		private TripwireVisual tripwireVisual_0;

		// Token: 0x04007E12 RID: 32274
		private Transform transform_0;

		// Token: 0x04007E13 RID: 32275
		private PreviewMaterialSetter previewMaterialSetter_0;

		// Token: 0x04007E14 RID: 32276
		private bool bool_4;

		// Token: 0x04007E15 RID: 32277
		private int int_1;

		// Token: 0x04007E16 RID: 32278
		private Vector3 vector3_0;

		// Token: 0x04007E17 RID: 32279
		private RaycastHit raycastHit_1;

		// Token: 0x04007E18 RID: 32280
		private RaycastHit raycastHit_2;

		// Token: 0x04007E19 RID: 32281
		private float float_5;

		// Token: 0x04007E1A RID: 32282
		private float float_6;

		// Token: 0x04007E1B RID: 32283
		private float float_7;

		// Token: 0x04007E1C RID: 32284
		private float float_8;

		// Token: 0x04007E1D RID: 32285
		private double double_0;

		// Token: 0x04007E1E RID: 32286
		private float float_9;

		// Token: 0x04007E1F RID: 32287
		[CompilerGenerated]
		private bool bool_5;

		// Token: 0x04007E20 RID: 32288
		[CompilerGenerated]
		private ETripwirePlanState etripwirePlanState_0;

		// Token: 0x04007E21 RID: 32289
		[CompilerGenerated]
		private bool bool_6;

		// Token: 0x04007E22 RID: 32290
		[CompilerGenerated]
		private Vector3 vector3_1;

		// Token: 0x04007E23 RID: 32291
		[CompilerGenerated]
		private Vector3 vector3_2;
	}
}
