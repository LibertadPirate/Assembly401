using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using UnityEngine;

namespace PlayerIcons
{
	// Token: 0x020009E6 RID: 2534
	[CreateAssetMenu(fileName = "PlayerIconCreatorSettings", menuName = "Scriptable objects/PlayerIconCreatorSettings")]
	public class PlayerIconCreatorSettings : ScriptableObject
	{
		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x060052C2 RID: 21186 RVA: 0x001AF303 File Offset: 0x001AD503
		public Vector3 LocalPosition
		{
			get
			{
				if (!this.isOrthographic)
				{
					return this.perspectiveLocalPosition;
				}
				return this.orthographicLocalPosition;
			}
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x060052C3 RID: 21187 RVA: 0x001AF31A File Offset: 0x001AD51A
		public Quaternion Rotation
		{
			get
			{
				return Quaternion.Euler(this.isOrthographic ? this.orthographicRotation : this.perspectiveRotation);
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x060052C4 RID: 21188 RVA: 0x001AF337 File Offset: 0x001AD537
		public RenderingPath RenderingPath
		{
			get
			{
				if (!this.isOrthographic)
				{
					return this.perspectiveRenderingPath;
				}
				return this.orthographicRenderingPath;
			}
		}

		// Token: 0x060052C5 RID: 21189 RVA: 0x001AF34E File Offset: 0x001AD54E
		public void SaveLastRequest(GClass932 lastRequest)
		{
			this.gclass932_0 = lastRequest;
		}

		// Token: 0x060052C6 RID: 21190 RVA: 0x003D5F28 File Offset: 0x003D4128
		public Task CheckForcePause(params GameObject[] objects)
		{
			PlayerIconCreatorSettings.Struct191 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.playerIconCreatorSettings_0 = this;
			@struct.objects = objects;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PlayerIconCreatorSettings.Struct191>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060052C7 RID: 21191 RVA: 0x001AF357 File Offset: 0x001AD557
		public bool TryForceRenderLastIco(out GClass929 icon)
		{
			if (this.gclass932_0 == null)
			{
				Debug.LogError("last request is empty");
				icon = null;
				return false;
			}
			this.isForceRenderActive = true;
			icon = Singleton<GClass927>.Instance.GetIcon(this.gclass932_0);
			return true;
		}

		// Token: 0x04004940 RID: 18752
		public const string PlayerIconCreatorSettingsName = "PlayerIconCreatorSettings";

		// Token: 0x04004941 RID: 18753
		public const float GRAPHIC_SETTINGS_PREPARE = 0.1f;

		// Token: 0x04004942 RID: 18754
		public const float MODEL_VIEW_PREPARE = 0.2f;

		// Token: 0x04004943 RID: 18755
		public const float BUNDLES_LOADED = 0.6f;

		// Token: 0x04004944 RID: 18756
		public const float PLAYER_BODY_INITED = 0.7f;

		// Token: 0x04004945 RID: 18757
		public const float MODEL_CREATED = 0.8f;

		// Token: 0x04004946 RID: 18758
		public const float SPRITE_RENDER_PREPARE = 0.9f;

		// Token: 0x04004947 RID: 18759
		[Space]
		public Vector3 orthographicLocalPosition = new Vector3(0f, -1.5f, 3f);

		// Token: 0x04004948 RID: 18760
		public Vector3 orthographicRotation = new Vector3(0f, 185f, 0f);

		// Token: 0x04004949 RID: 18761
		public RenderingPath orthographicRenderingPath;

		// Token: 0x0400494A RID: 18762
		public float orthographicSize = 0.4f;

		// Token: 0x0400494B RID: 18763
		[Space]
		public Vector3 perspectiveLocalPosition = new Vector3(0f, -1.5f, 1.5f);

		// Token: 0x0400494C RID: 18764
		public Vector3 perspectiveRotation = new Vector3(0f, 185f, 0f);

		// Token: 0x0400494D RID: 18765
		public RenderingPath perspectiveRenderingPath;

		// Token: 0x0400494E RID: 18766
		[Space]
		public bool isOrthographic = true;

		// Token: 0x0400494F RID: 18767
		[Space]
		[Range(0.01f, 179f)]
		public float fieldOfView = 30f;

		// Token: 0x04004950 RID: 18768
		public float nearClipPlane = 0.3f;

		// Token: 0x04004951 RID: 18769
		public float farClipPlane = 10f;

		// Token: 0x04004952 RID: 18770
		[Space]
		public bool isForceRenderActive;

		// Token: 0x04004953 RID: 18771
		[Space]
		public bool isForceSetHelmetState;

		// Token: 0x04004954 RID: 18772
		public bool isHelmetOn;

		// Token: 0x04004955 RID: 18773
		[Space]
		public Vector2 textureSize = new Vector2(500f, 450f);

		// Token: 0x04004956 RID: 18774
		[Space]
		public List<MeshMaterialSetting> meshMaterialSettings = new List<MeshMaterialSetting>();

		// Token: 0x04004957 RID: 18775
		[Space]
		public bool isEnablePreview;

		// Token: 0x04004958 RID: 18776
		[NonSerialized]
		public bool isEditInProgress;

		// Token: 0x04004959 RID: 18777
		private GClass932 gclass932_0;

		// Token: 0x0200263B RID: 9787
		[CompilerGenerated]
		[Serializable]
		public class Class738
		{
			// Token: 0x060118FF RID: 71935 RVA: 0x00236C2E File Offset: 0x00234E2E
			public void method_0(GameObject o)
			{
				o.SetActive(true);
			}

			// Token: 0x0400DFCC RID: 57292
			public static readonly PlayerIconCreatorSettings.Class738 class738_0 = new PlayerIconCreatorSettings.Class738();

			// Token: 0x0400DFCD RID: 57293
			public static Action<GameObject> action_0;
		}
	}
}
