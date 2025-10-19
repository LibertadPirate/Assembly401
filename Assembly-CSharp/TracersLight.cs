using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using JsonType;
using UnityEngine;

// Token: 0x020008FD RID: 2301
public class TracersLight : MonoBehaviour
{
	// Token: 0x06004A46 RID: 19014 RVA: 0x001A940F File Offset: 0x001A760F
	public void Awake()
	{
		this.list_1 = new List<TracersLight.Class654>();
	}

	// Token: 0x06004A47 RID: 19015 RVA: 0x003A55F8 File Offset: 0x003A37F8
	public void Update()
	{
		try
		{
			this.method_0();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			Debug.LogError("traces light are stoped");
			base.enabled = false;
		}
	}

	// Token: 0x06004A48 RID: 19016 RVA: 0x003A5638 File Offset: 0x003A3838
	public void method_0()
	{
		if (this.list_1 == null)
		{
			this.list_1 = new List<TracersLight.Class654>();
		}
		if (this.list_1.Count > 0)
		{
			this.list_1.Clear();
		}
		if (!Singleton<GameWorld>.Instantiated)
		{
			return;
		}
		if (Singleton<GameWorld>.Instance.SharedBallisticsCalculator != null)
		{
			this.method_1(Singleton<GameWorld>.Instance.SharedBallisticsCalculator);
		}
		if (Singleton<GameWorld>.Instance.ClientBallisticCalculator != null)
		{
			this.method_1(Singleton<GameWorld>.Instance.ClientBallisticCalculator);
		}
		if (this.list_1.Count > 0)
		{
			this.method_5();
			this.bool_0 = true;
			return;
		}
		if (this.bool_0)
		{
			this.method_6();
			this.bool_0 = false;
		}
	}

	// Token: 0x06004A49 RID: 19017 RVA: 0x003A56E4 File Offset: 0x003A38E4
	public void method_1(ISharedBallisticsCalculator ballisticsCalculator)
	{
		for (int i = 0; i < ballisticsCalculator.ActiveShotsCount; i++)
		{
			EftBulletClass activeShot = ballisticsCalculator.GetActiveShot(i);
			if (activeShot.GetTimeSinceShot < this._maxFlyingTime && !activeShot.ShotProcessed)
			{
				this.method_2(activeShot);
			}
		}
	}

	// Token: 0x06004A4A RID: 19018 RVA: 0x003A5728 File Offset: 0x003A3928
	public void method_2(EftBulletClass shot)
	{
		AmmoItemClass ammoItemClass = (AmmoItemClass)shot.Ammo;
		if (!ammoItemClass.Tracer)
		{
			return;
		}
		List<Vector3> positionHistory = shot.PositionHistory;
		if (positionHistory.Count < 2)
		{
			return;
		}
		Vector3 vector = positionHistory[positionHistory.Count - 2];
		Vector3 vector2 = positionHistory[positionHistory.Count - 1];
		float sqrMagnitude = (vector2 - vector).sqrMagnitude;
		if (sqrMagnitude < 0.001f)
		{
			return;
		}
		if (positionHistory.Count == 2 && sqrMagnitude < TracersLight.float_0)
		{
			return;
		}
		this.Color = ammoItemClass.TracerColor.ToColor();
		if (ammoItemClass.TracerColor == TaxonomyColor.tracerYellow)
		{
			this.method_4(shot, vector, vector2);
			return;
		}
		this.method_3(shot, vector, vector2);
	}

	// Token: 0x06004A4B RID: 19019 RVA: 0x003A57D8 File Offset: 0x003A39D8
	public void method_3(EftBulletClass shot, Vector3 p0, Vector3 p1)
	{
		Vector3 normalized = (p1 - p0).normalized;
		float time = shot.GetTimeSinceShot / this._maxFlyingTime;
		float sizePercent = this._sizeTimeCurve.Evaluate(time);
		Color color = this.Color;
		float num = this._colorAlphaCurve.Evaluate(time);
		color.a *= num;
		Color backCurrentTracerColor = color;
		float speed = shot.VelocityMagnitude * this._speedModifier;
		this.list_1.Add(new TracersLight.Class654(p1, normalized, color, backCurrentTracerColor, sizePercent, speed));
	}

	// Token: 0x06004A4C RID: 19020 RVA: 0x003A5860 File Offset: 0x003A3A60
	public void method_4(EftBulletClass shot, Vector3 p0, Vector3 p1)
	{
		if (shot.GetTimeSinceShot > this._grenadeFlyingMaxTime)
		{
			return;
		}
		Vector3 normalized = (p1 - p0).normalized;
		float num = shot.GetTimeSinceShot / this._grenadeFlyingMaxTime;
		float num2 = this._sizeTimeCurve.Evaluate(num);
		Color color = this.Color;
		float num3 = 1f - num;
		color.a *= num3;
		float speed = shot.VelocityMagnitude * this._grenadeSpeedModifier;
		num2 *= this._grenadeSizeCoef;
		this.list_1.Add(new TracersLight.Class654(p1, normalized, color, Color.clear, num2, speed));
	}

	// Token: 0x06004A4D RID: 19021 RVA: 0x003A58F8 File Offset: 0x003A3AF8
	public void method_5()
	{
		Vector3[] array = new Vector3[12 * this.list_1.Count];
		int[] array2 = new int[18 * this.list_1.Count];
		Vector2[] array3 = new Vector2[12 * this.list_1.Count];
		Color[] array4 = new Color[array.Length];
		for (int i = 0; i < this.list_1.Count; i++)
		{
			float speed = this.list_1[i].Speed;
			float num = 0.5f * this.list_1[i].SizePercent;
			array[12 * i] = new Vector3(-num, -num, -0.03f * speed);
			array[1 + 12 * i] = new Vector3(num, -num, -0.03f * speed);
			array[2 + 12 * i] = new Vector3(num, num, -0.03f * speed);
			array[3 + 12 * i] = new Vector3(-num, num, -0.03f * speed);
			array[4 + 12 * i] = new Vector3(0f, -num, 0f);
			array[5 + 12 * i] = new Vector3(0f, -num, -speed);
			array[6 + 12 * i] = new Vector3(0f, num, -speed);
			array[7 + 12 * i] = new Vector3(0f, num, 0f);
			array[8 + 12 * i] = new Vector3(-num, 0f, 0f);
			array[9 + 12 * i] = new Vector3(-num, 0f, -speed);
			array[10 + 12 * i] = new Vector3(num, 0f, -speed);
			array[11 + 12 * i] = new Vector3(num, 0f, 0f);
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3.OrthoNormalize(ref this.list_1[i].Direction, ref zero, ref zero2);
			Matrix4x4 matrix4x = Matrix4x4.LookAt(Vector3.zero, this.list_1[i].Direction, zero);
			for (int j = 0; j < 12; j++)
			{
				array[i * 12 + j] = matrix4x.MultiplyPoint3x4(array[i * 12 + j]);
				array[i * 12 + j] += this.list_1[i].PositionShift;
			}
			array2[18 * i] = 12 * i;
			array2[1 + 18 * i] = 1 + 12 * i;
			array2[2 + 18 * i] = 2 + 12 * i;
			array2[3 + 18 * i] = 12 * i;
			array2[4 + 18 * i] = 2 + 12 * i;
			array2[5 + 18 * i] = 3 + 12 * i;
			array2[6 + 18 * i] = 4 + 12 * i;
			array2[7 + 18 * i] = 5 + 12 * i;
			array2[8 + 18 * i] = 6 + 12 * i;
			array2[9 + 18 * i] = 4 + 12 * i;
			array2[10 + 18 * i] = 6 + 12 * i;
			array2[11 + 18 * i] = 7 + 12 * i;
			array2[12 + 18 * i] = 8 + 12 * i;
			array2[13 + 18 * i] = 9 + 12 * i;
			array2[14 + 18 * i] = 10 + 12 * i;
			array2[15 + 18 * i] = 8 + 12 * i;
			array2[16 + 18 * i] = 10 + 12 * i;
			array2[17 + 18 * i] = 11 + 12 * i;
			array3[12 * i] = new Vector2(0.5f, 0.5f);
			array3[1 + 12 * i] = new Vector2(1f, 0.5f);
			array3[2 + 12 * i] = new Vector2(1f, 1f);
			array3[3 + 12 * i] = new Vector2(0.5f, 1f);
			array3[4 + 12 * i] = new Vector2(0f, 0f);
			array3[5 + 12 * i] = new Vector2(1f, 0f);
			array3[6 + 12 * i] = new Vector2(1f, 0.5f);
			array3[7 + 12 * i] = new Vector2(0f, 0.5f);
			array3[8 + 12 * i] = new Vector2(0f, 0f);
			array3[9 + 12 * i] = new Vector2(1f, 0f);
			array3[10 + 12 * i] = new Vector2(1f, 0.5f);
			array3[11 + 12 * i] = new Vector2(0f, 0.5f);
			for (int k = 0; k < 12; k++)
			{
				array4[k + 12 * i] = ((k < 4) ? this.list_1[i].BackCurrentTracerColor : this.list_1[i].CurrentTracerColor);
			}
		}
		Mesh mesh = this._tracersMF.mesh;
		mesh.Clear();
		mesh.vertices = array;
		mesh.triangles = array2;
		mesh.uv = array3;
		mesh.colors = array4;
		mesh.RecalculateNormals();
	}

	// Token: 0x06004A4E RID: 19022 RVA: 0x001A941C File Offset: 0x001A761C
	public void method_6()
	{
		this._tracersMF.mesh.Clear();
	}

	// Token: 0x04004098 RID: 16536
	[ColorUsage(true, true, 0f, 8f, 0.125f, 3f)]
	public Color Color;

	// Token: 0x04004099 RID: 16537
	[SerializeField]
	private float _maxFlyingTime = 7f;

	// Token: 0x0400409A RID: 16538
	[SerializeField]
	private AnimationCurve _sizeTimeCurve;

	// Token: 0x0400409B RID: 16539
	[SerializeField]
	private AnimationCurve _colorAlphaCurve;

	// Token: 0x0400409C RID: 16540
	[SerializeField]
	private float _grenadeFlyingMaxTime = 0.25f;

	// Token: 0x0400409D RID: 16541
	[SerializeField]
	private float _grenadeSizeCoef = 0.15f;

	// Token: 0x0400409E RID: 16542
	[SerializeField]
	private MeshFilter _tracersMF;

	// Token: 0x0400409F RID: 16543
	[SerializeField]
	private float _speedModifier = 0.005f;

	// Token: 0x040040A0 RID: 16544
	[SerializeField]
	private float _grenadeSpeedModifier = 0.02f;

	// Token: 0x040040A1 RID: 16545
	private List<ISharedBallisticsCalculator> list_0;

	// Token: 0x040040A2 RID: 16546
	private List<TracersLight.Class654> list_1;

	// Token: 0x040040A3 RID: 16547
	private bool bool_0;

	// Token: 0x040040A4 RID: 16548
	private bool bool_1;

	// Token: 0x040040A5 RID: 16549
	private static readonly float float_0 = 100f;

	// Token: 0x020025A1 RID: 9633
	public class Class654
	{
		// Token: 0x06011770 RID: 71536 RVA: 0x00235805 File Offset: 0x00233A05
		public Class654(Vector3 positionShift, Vector3 direction, Color currentTracerColor, Color backCurrentTracerColor, float sizePercent, float speed)
		{
			this.PositionShift = positionShift;
			this.Direction = direction;
			this.CurrentTracerColor = currentTracerColor;
			this.BackCurrentTracerColor = backCurrentTracerColor;
			this.SizePercent = sizePercent;
			this.Speed = speed;
		}

		// Token: 0x0400DD8B RID: 56715
		public readonly Color BackCurrentTracerColor;

		// Token: 0x0400DD8C RID: 56716
		public readonly Color CurrentTracerColor;

		// Token: 0x0400DD8D RID: 56717
		public Vector3 Direction;

		// Token: 0x0400DD8E RID: 56718
		public readonly Vector3 PositionShift;

		// Token: 0x0400DD8F RID: 56719
		public readonly float SizePercent;

		// Token: 0x0400DD90 RID: 56720
		public readonly float Speed;
	}
}
