using System;
using System.Collections;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.CameraControl;
using UnityEngine;

// Token: 0x0200072A RID: 1834
public class FlyingBulletSoundPlayer : BulletSoundPlayer
{
	// Token: 0x06003CC9 RID: 15561 RVA: 0x00362B88 File Offset: 0x00360D88
	public override void Init(Camera camera, PlayerCameraController playerCameraController)
	{
		this.prismEffects_0 = camera.GetComponent<PrismEffects>();
		this.float_0 = this.prismEffects_0.vignetteEnd;
		this.player_0 = playerCameraController.Player;
		this.float_1 = 0f;
		if (this.player_0 == null)
		{
			Debug.LogError("Sorry Dimon, tyt nikogo");
		}
	}

	// Token: 0x06003CCA RID: 15562 RVA: 0x00362BE4 File Offset: 0x00360DE4
	public override void TryShot(EftBulletClass shot, Camera camera, string id, int currentIndex)
	{
		if (!this.dictionary_0.ContainsKey(id))
		{
			this.dictionary_0.Add(id, 0);
			return;
		}
		if (this.dictionary_0[id] >= currentIndex)
		{
			return;
		}
		Vector3 start = shot.PositionHistory[this.dictionary_0[id]];
		Vector3 end = shot.PositionHistory[currentIndex];
		Vector3 vector = GClass897.CalculateNormalFromPoint(start, end, camera.transform.position);
		if (vector != Vector3.zero)
		{
			this.method_1(shot, camera.transform.forward, vector);
		}
		this.dictionary_0[id] = currentIndex;
	}

	// Token: 0x06003CCB RID: 15563 RVA: 0x0019FD09 File Offset: 0x0019DF09
	public void Awake()
	{
		this.dictionary_0 = new Dictionary<string, int>();
		GClass897.OnSniperZoneShoot += this.method_0;
	}

	// Token: 0x06003CCC RID: 15564 RVA: 0x0019FD27 File Offset: 0x0019DF27
	public void OnDestroy()
	{
		GClass897.OnSniperZoneShoot -= this.method_0;
		this.method_7();
	}

	// Token: 0x06003CCD RID: 15565 RVA: 0x0019FD40 File Offset: 0x0019DF40
	public void method_0(SonicBulletSoundPlayer.GClass898 obj)
	{
		base.StartCoroutine(this.method_4());
	}

	// Token: 0x06003CCE RID: 15566 RVA: 0x00362C84 File Offset: 0x00360E84
	public void method_1(EftBulletClass shot, Vector3 forward, Vector3 normal)
	{
		float magnitude = normal.magnitude;
		if (magnitude > this._minMaxRadius.y)
		{
			return;
		}
		string id = shot.Ammo.Id + shot.FragmentIndex.ToString();
		BallisticCollider hittedBallisticCollider = shot.HittedBallisticCollider;
		if (hittedBallisticCollider != null && hittedBallisticCollider.GetType() == typeof(BodyPartCollider))
		{
			this.method_2(id);
			return;
		}
		this.method_7();
		this.coroutine_0 = base.StartCoroutine(this.method_3(id, forward, normal, magnitude));
	}

	// Token: 0x06003CCF RID: 15567 RVA: 0x00362D10 File Offset: 0x00360F10
	public void method_2(string id)
	{
		int num = this.int_0 + 1;
		this.int_0 = num;
		int num2 = num % this.string_0.Length;
		this.string_0[num2] = id;
	}

	// Token: 0x06003CD0 RID: 15568 RVA: 0x0019FD4F File Offset: 0x0019DF4F
	public IEnumerator method_3(string id, Vector3 forward, Vector3 normal, float magnitude)
	{
		yield return null;
		yield return null;
		if (Array.IndexOf<string>(this.string_0, id) > 0)
		{
			yield break;
		}
		this.method_2(id);
		float num = Mathf.InverseLerp(this._minMaxRadius.y, this._minMaxRadius.x, magnitude);
		if (Time.time > this.float_1)
		{
			int num2 = UnityEngine.Random.Range(0, this._sources.Length - 1);
			AudioClip audioClip = this._sources[num2];
			float panStereo = GClass897.CalculatePan(forward, normal);
			Singleton<BetterAudio>.Instance.PlayNonspatial(audioClip, BetterAudio.AudioSourceGroupType.Environment, panStereo, num, null);
			this.float_1 = Time.time + audioClip.length;
		}
		this.method_5(num);
		this.player_0.IncreaseAwareness(5f * (1f + num));
		yield break;
	}

	// Token: 0x06003CD1 RID: 15569 RVA: 0x0019FD7B File Offset: 0x0019DF7B
	public IEnumerator method_4()
	{
		yield return null;
		yield return null;
		int num = UnityEngine.Random.Range(0, this._sources.Length - 1);
		float panStereo = UnityEngine.Random.Range(-0.9f, 0.9f);
		float num2 = Mathf.InverseLerp(this._minMaxRadius.y, this._minMaxRadius.x, UnityEngine.Random.Range(0.5f, 1f));
		Singleton<BetterAudio>.Instance.PlayNonspatial(this._sources[num], BetterAudio.AudioSourceGroupType.Environment, panStereo, num2, null);
		this.method_5(num2);
		this.player_0.IncreaseAwareness(5f * (1f + num2));
		yield break;
	}

	// Token: 0x06003CD2 RID: 15570 RVA: 0x00362D44 File Offset: 0x00360F44
	public void method_5(float coef)
	{
		if (this.ienumerator_0 != null)
		{
			base.StopCoroutine(this.ienumerator_0);
		}
		this.prismEffects_0.vignetteEnd = this.float_0;
		this.ienumerator_0 = this.method_6(this.prismEffects_0.vignetteEnd, coef);
		base.StartCoroutine(this.ienumerator_0);
	}

	// Token: 0x06003CD3 RID: 15571 RVA: 0x0019FD8A File Offset: 0x0019DF8A
	public IEnumerator method_6(float savedValue, float coef)
	{
		FlyingBulletSoundPlayer.Class521 @class = new FlyingBulletSoundPlayer.Class521(0);
		@class.flyingBulletSoundPlayer_0 = this;
		@class.savedValue = savedValue;
		@class.coef = coef;
		return @class;
	}

	// Token: 0x06003CD4 RID: 15572 RVA: 0x0019FDA7 File Offset: 0x0019DFA7
	public void method_7()
	{
		if (this.coroutine_0 == null)
		{
			return;
		}
		base.StopCoroutine(this.coroutine_0);
		this.coroutine_0 = null;
	}

	// Token: 0x040031E8 RID: 12776
	[SerializeField]
	private AudioClip[] _sources;

	// Token: 0x040031E9 RID: 12777
	[SerializeField]
	[GAttribute6(0f, 10f, -1f)]
	private Vector2 _minMaxRadius = new Vector2(0f, 10f);

	// Token: 0x040031EA RID: 12778
	[SerializeField]
	private AnimationCurve _vignette;

	// Token: 0x040031EB RID: 12779
	[SerializeField]
	private float _vignetteTime = 0.4f;

	// Token: 0x040031EC RID: 12780
	[SerializeField]
	private float _vignetteDelta = 0.2f;

	// Token: 0x040031ED RID: 12781
	private List<BallisticsCalculator> list_0;

	// Token: 0x040031EE RID: 12782
	private Dictionary<string, int> dictionary_0;

	// Token: 0x040031EF RID: 12783
	private string[] string_0 = new string[20];

	// Token: 0x040031F0 RID: 12784
	private int int_0;

	// Token: 0x040031F1 RID: 12785
	private PrismEffects prismEffects_0;

	// Token: 0x040031F2 RID: 12786
	private float float_0 = 0.4f;

	// Token: 0x040031F3 RID: 12787
	private IEnumerator ienumerator_0;

	// Token: 0x040031F4 RID: 12788
	private Player player_0;

	// Token: 0x040031F5 RID: 12789
	private Coroutine coroutine_0;

	// Token: 0x040031F6 RID: 12790
	private float float_1;
}
