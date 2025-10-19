using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001218 RID: 4632
	public class HalloweenEventVisual : MonoBehaviour
	{
		// Token: 0x06009153 RID: 37203 RVA: 0x001D960A File Offset: 0x001D780A
		public void Start()
		{
			if (HalloweenEventControllerClass.Instance != null)
			{
				this.method_0();
				return;
			}
			HalloweenEventControllerClass.OnInitialized += this.method_0;
		}

		// Token: 0x06009154 RID: 37204 RVA: 0x001D962B File Offset: 0x001D782B
		public void OnDestroy()
		{
			this.method_8();
			this.bool_0 = false;
			this._visuals = null;
		}

		// Token: 0x06009155 RID: 37205 RVA: 0x001D9641 File Offset: 0x001D7841
		public void method_0()
		{
			HalloweenEventControllerClass.OnInitialized -= this.method_0;
			HalloweenEventControllerClass.Instance.RegisterClientVisual(this);
		}

		// Token: 0x06009156 RID: 37206 RVA: 0x004B0D98 File Offset: 0x004AEF98
		public void Initialize(Vector3[] positions)
		{
			if (this.bool_0)
			{
				return;
			}
			this._visuals = new HalloweenVisualContainer[positions.Length];
			for (int i = 0; i < positions.Length; i++)
			{
				this._visuals[i] = UnityEngine.Object.Instantiate<HalloweenVisualContainer>(this._container, positions[i], Quaternion.identity);
				this._visuals[i].transform.SetParent(base.transform);
				this._visuals[i].Initialize(positions[i]);
			}
			this.bool_0 = true;
		}

		// Token: 0x06009157 RID: 37207 RVA: 0x004B0E1C File Offset: 0x004AF01C
		public void ForceDestroy()
		{
			if (this.bool_0 && this._visuals != null && this._visuals.Length != 0)
			{
				HalloweenVisualContainer[] visuals = this._visuals;
				for (int i = 0; i < visuals.Length; i++)
				{
					UnityEngine.Object.Destroy(visuals[i].gameObject);
				}
				this.bool_0 = false;
				return;
			}
		}

		// Token: 0x06009158 RID: 37208 RVA: 0x001D965F File Offset: 0x001D785F
		public void StartEventVisual(int secToChange, bool force = false)
		{
			if (force)
			{
				secToChange = 1;
			}
			this.method_4(1f, secToChange, new Action(this.method_1));
		}

		// Token: 0x06009159 RID: 37209 RVA: 0x001D9681 File Offset: 0x001D7881
		public void StopEventVisual(int secToChange, bool force = false)
		{
			if (force)
			{
				secToChange = 1;
			}
			this.method_3(0f, secToChange, new Action(this.method_2), null);
		}

		// Token: 0x0600915A RID: 37210 RVA: 0x004B0E6C File Offset: 0x004AF06C
		public void SwitchLight(bool value)
		{
			HalloweenVisualContainer[] visuals = this._visuals;
			for (int i = 0; i < visuals.Length; i++)
			{
				visuals[i].SwitchLight(value);
			}
		}

		// Token: 0x0600915B RID: 37211 RVA: 0x004B0E98 File Offset: 0x004AF098
		public void SwitchSign(bool value)
		{
			HalloweenVisualContainer[] visuals = this._visuals;
			for (int i = 0; i < visuals.Length; i++)
			{
				visuals[i].SwitchSight(value);
			}
		}

		// Token: 0x0600915C RID: 37212 RVA: 0x001D96A4 File Offset: 0x001D78A4
		public void method_1()
		{
			if (!this.bool_0)
			{
				return;
			}
			this.SwitchSign(true);
			this.SwitchLight(true);
		}

		// Token: 0x0600915D RID: 37213 RVA: 0x001D96BD File Offset: 0x001D78BD
		public void method_2()
		{
			if (!this.bool_0)
			{
				return;
			}
			this.SwitchSign(false);
			this.SwitchLight(false);
		}

		// Token: 0x0600915E RID: 37214 RVA: 0x001D96D6 File Offset: 0x001D78D6
		public void method_3(float timeFromStartEvent, int secToChange, Action callbackBefore, Action callbackAfter)
		{
			this.method_8();
			this.ienumerator_0 = this.method_7(timeFromStartEvent, secToChange, callbackBefore, callbackAfter);
			base.StartCoroutine(this.ienumerator_0);
		}

		// Token: 0x0600915F RID: 37215 RVA: 0x001D96FC File Offset: 0x001D78FC
		public void method_4(float timeFromStartEvent, int secToChange, Action callback)
		{
			this.method_8();
			this.ienumerator_0 = this.method_6(timeFromStartEvent, secToChange, callback);
			base.StartCoroutine(this.ienumerator_0);
		}

		// Token: 0x06009160 RID: 37216 RVA: 0x001D9720 File Offset: 0x001D7920
		public float method_5(int secToChange, float value)
		{
			return Mathf.Max((float)secToChange - value, 0f);
		}

		// Token: 0x06009161 RID: 37217 RVA: 0x001D9730 File Offset: 0x001D7930
		public IEnumerator method_6(float time, int secToChange, Action callback)
		{
			HalloweenEventVisual.Class1469 @class = new HalloweenEventVisual.Class1469(0);
			@class.halloweenEventVisual_0 = this;
			@class.time = time;
			@class.secToChange = secToChange;
			@class.callback = callback;
			return @class;
		}

		// Token: 0x06009162 RID: 37218 RVA: 0x001D9754 File Offset: 0x001D7954
		public IEnumerator method_7(float time, int secToChange, Action callbackBefore, Action callbackAfter)
		{
			HalloweenEventVisual.Class1470 @class = new HalloweenEventVisual.Class1470(0);
			@class.halloweenEventVisual_0 = this;
			@class.time = time;
			@class.secToChange = secToChange;
			@class.callbackBefore = callbackBefore;
			@class.callbackAfter = callbackAfter;
			return @class;
		}

		// Token: 0x06009163 RID: 37219 RVA: 0x004B0EC4 File Offset: 0x004AF0C4
		public void DebugSpawnAllPlaces()
		{
			AIPlaceInfoHolder aiplaceInfoHolder = UnityEngine.Object.FindObjectOfType<AIPlaceInfoHolder>();
			List<AIPlaceInfoHalloweenCircle> list = new List<AIPlaceInfoHalloweenCircle>();
			foreach (AIPlaceInfo aiplaceInfo in aiplaceInfoHolder.Places)
			{
				AIPlaceInfoHalloweenCircle aiplaceInfoHalloweenCircle = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoHalloweenCircle;
				if (aiplaceInfoHalloweenCircle != null && aiplaceInfoHalloweenCircle.CastPoints.Count > 0)
				{
					list.Add(aiplaceInfoHalloweenCircle);
				}
			}
			if (list.IsNullOrEmpty<AIPlaceInfoHalloweenCircle>())
			{
				Debug.LogError("Can't find any halloween circles");
				return;
			}
			Vector3[] positions = list.Select(new Func<AIPlaceInfoHalloweenCircle, Vector3>(HalloweenEventVisual.Class1468.class1468_0.method_0)).ToArray<Vector3>();
			this.Initialize(positions);
			this.StartEventVisual(1, true);
		}

		// Token: 0x06009164 RID: 37220 RVA: 0x001D9780 File Offset: 0x001D7980
		public void method_8()
		{
			if (this.ienumerator_0 == null)
			{
				return;
			}
			base.StopCoroutine(this.ienumerator_0);
			this.ienumerator_0 = null;
		}

		// Token: 0x040079AF RID: 31151
		private const int int_0 = 1;

		// Token: 0x040079B0 RID: 31152
		private bool bool_0;

		// Token: 0x040079B1 RID: 31153
		private IEnumerator ienumerator_0;

		// Token: 0x040079B2 RID: 31154
		[SerializeField]
		private HalloweenVisualContainer _container;

		// Token: 0x040079B3 RID: 31155
		[SerializeField]
		private HalloweenVisualContainer[] _visuals;

		// Token: 0x02002A94 RID: 10900
		[CompilerGenerated]
		[Serializable]
		public class Class1468
		{
			// Token: 0x06012A6D RID: 76397 RVA: 0x00242F72 File Offset: 0x00241172
			public Vector3 method_0(AIPlaceInfoHalloweenCircle place)
			{
				return place.CenterPoint.transform.position;
			}

			// Token: 0x0400F1BD RID: 61885
			public static readonly HalloweenEventVisual.Class1468 class1468_0 = new HalloweenEventVisual.Class1468();

			// Token: 0x0400F1BE RID: 61886
			public static Func<AIPlaceInfoHalloweenCircle, Vector3> func_0;
		}
	}
}
