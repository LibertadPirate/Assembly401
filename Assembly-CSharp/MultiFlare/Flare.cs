using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace MultiFlare
{
	// Token: 0x020009A2 RID: 2466
	[Serializable]
	public class Flare
	{
		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x060050D0 RID: 20688 RVA: 0x001ADD27 File Offset: 0x001ABF27
		public static string ScalePropertyName
		{
			get
			{
				return "_scale";
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x060050D1 RID: 20689 RVA: 0x001ADD2E File Offset: 0x001ABF2E
		public static string AlphaPropertyName
		{
			get
			{
				return "_alpha";
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x060050D2 RID: 20690 RVA: 0x001ADD35 File Offset: 0x001ABF35
		public static string MinDistPropertyName
		{
			get
			{
				return "_minDist";
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x060050D3 RID: 20691 RVA: 0x001ADD3C File Offset: 0x001ABF3C
		public static string MaxDistPropertyName
		{
			get
			{
				return "_maxDist";
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x060050D4 RID: 20692 RVA: 0x001ADD43 File Offset: 0x001ABF43
		public static string MinScalePropertyName
		{
			get
			{
				return "_minScale";
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x060050D5 RID: 20693 RVA: 0x001ADD4A File Offset: 0x001ABF4A
		public static string MaxScalePropertyName
		{
			get
			{
				return "_maxScale";
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x060050D6 RID: 20694 RVA: 0x001ADD51 File Offset: 0x001ABF51
		public static string MinAlphaPropertyName
		{
			get
			{
				return "_minAlpha";
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x060050D7 RID: 20695 RVA: 0x001ADD58 File Offset: 0x001ABF58
		public static string MaxAlphaPropertyName
		{
			get
			{
				return "_maxAlpha";
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x060050D8 RID: 20696 RVA: 0x001ADD5F File Offset: 0x001ABF5F
		public static string ColorPropertyName
		{
			get
			{
				return "_color";
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x060050D9 RID: 20697 RVA: 0x001ADD66 File Offset: 0x001ABF66
		public static string TexIdPropertyName
		{
			get
			{
				return "_texId";
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x060050DA RID: 20698 RVA: 0x001ADD6D File Offset: 0x001ABF6D
		public static string FlareTypePropertyName
		{
			get
			{
				return "_flareType";
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x060050DB RID: 20699 RVA: 0x001ADD74 File Offset: 0x001ABF74
		public Vector2 Scale
		{
			get
			{
				return this._scale;
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x060050DC RID: 20700 RVA: 0x001ADD7C File Offset: 0x001ABF7C
		public float Alpha
		{
			get
			{
				return this._alpha;
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x060050DD RID: 20701 RVA: 0x001ADD84 File Offset: 0x001ABF84
		public float MinDist
		{
			get
			{
				return this._minDist;
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x060050DE RID: 20702 RVA: 0x001ADD8C File Offset: 0x001ABF8C
		public float MaxDist
		{
			get
			{
				return this._maxDist;
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x060050DF RID: 20703 RVA: 0x001ADD94 File Offset: 0x001ABF94
		public float MinScale
		{
			get
			{
				return this._minScale;
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x060050E0 RID: 20704 RVA: 0x001ADD9C File Offset: 0x001ABF9C
		public float MaxScale
		{
			get
			{
				return this._maxScale;
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x060050E1 RID: 20705 RVA: 0x001ADDA4 File Offset: 0x001ABFA4
		public float MinAlpha
		{
			get
			{
				return this._minAlpha;
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x060050E2 RID: 20706 RVA: 0x001ADDAC File Offset: 0x001ABFAC
		public float MaxAlpha
		{
			get
			{
				return this._maxAlpha;
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x060050E3 RID: 20707 RVA: 0x001ADDB4 File Offset: 0x001ABFB4
		public Color Color
		{
			get
			{
				return this._color;
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x060050E4 RID: 20708 RVA: 0x001ADDBC File Offset: 0x001ABFBC
		public FlareType FlareType
		{
			get
			{
				return this._flareType;
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x060050E5 RID: 20709 RVA: 0x001ADDC4 File Offset: 0x001ABFC4
		public int TexId
		{
			get
			{
				return this._texId;
			}
		}

		// Token: 0x04004790 RID: 18320
		[Tooltip("Размер выбранной флары - ширина и высота")]
		[SerializeField]
		[FormerlySerializedAs("Scale")]
		public Vector2 _scale;

		// Token: 0x04004791 RID: 18321
		[Tooltip("Прозрачность выбранной флары")]
		[SerializeField]
		[FormerlySerializedAs("Alpha")]
		[Range(0f, 1f)]
		public float _alpha;

		// Token: 0x04004792 RID: 18322
		[Tooltip("Цвет выбранной флары")]
		[SerializeField]
		[FormerlySerializedAs("Color")]
		public Color _color;

		// Token: 0x04004793 RID: 18323
		[Tooltip("Тип выбранной флары. В зависимости от типа, флары могут иметь специфическую логику отображения или материал. Общие настройки каждого типа можно найти в FlareSceneSettings внутри скриптовой сцены. Более опдробно о типах флар можно узнать из документации")]
		[SerializeField]
		[FormerlySerializedAs("Type")]
		public FlareType _flareType;

		// Token: 0x04004794 RID: 18324
		[Tooltip("Расстояние, которое определяет размер и прозрачность флары. Когда расстояние от камеры до флары больше или равно End, ее размер(Scale) будет умножен на MaxScale. Когда расстояние от камеры до флары меньше или равно Start, ее размер(Scale) будет умножен на MinScale. Промежуточные значения будут линейно интерполированные между этими граничными значениями. Аналогично будет вычислена прозрачность.")]
		[SerializeField]
		[FormerlySerializedAs("MinDist")]
		public float _minDist;

		// Token: 0x04004795 RID: 18325
		[SerializeField]
		[FormerlySerializedAs("MaxDist")]
		public float _maxDist;

		// Token: 0x04004796 RID: 18326
		[Tooltip("Диапазон изменения размера флары в зависимости от знвчения DistanceRange")]
		[SerializeField]
		[FormerlySerializedAs("MinScale")]
		public float _minScale;

		// Token: 0x04004797 RID: 18327
		[SerializeField]
		[FormerlySerializedAs("MaxScale")]
		public float _maxScale;

		// Token: 0x04004798 RID: 18328
		[Tooltip("Диапазон изменения прозрачности флары в зависимости от знвчения DistanceRange")]
		[SerializeField]
		[FormerlySerializedAs("MinAlpha")]
		public float _minAlpha;

		// Token: 0x04004799 RID: 18329
		[SerializeField]
		[FormerlySerializedAs("MaxAlpha")]
		public float _maxAlpha;

		// Token: 0x0400479A RID: 18330
		[Tooltip("Текстура флары. Все текстуры собранны в атлас. Значения атласа можно найти в FlareSceneSettings")]
		[SerializeField]
		[FormerlySerializedAs("TextureId")]
		public int _texId;
	}
}
