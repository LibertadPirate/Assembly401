using System;

// Token: 0x020004BF RID: 1215
[Serializable]
public class BotGlobalLayData
{
	// Token: 0x17000709 RID: 1801
	// (get) Token: 0x06002902 RID: 10498 RVA: 0x00191EF9 File Offset: 0x001900F9
	public float DIST_LAY_CHECK
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x06002903 RID: 10499 RVA: 0x0031947C File Offset: 0x0031767C
	public BotGlobalLayData()
	{
		this.Update();
	}

	// Token: 0x06002904 RID: 10500 RVA: 0x0031955C File Offset: 0x0031775C
	public void Update()
	{
		this.DIST_ENEMY_GETUP_LAY_SQRT = this.DIST_ENEMY_GETUP_LAY * this.DIST_ENEMY_GETUP_LAY;
		this.DIST_ENEMY_NULL_DANGER_LAY_SQRT = this.DIST_ENEMY_NULL_DANGER_LAY * this.DIST_ENEMY_NULL_DANGER_LAY;
		this.DIST_TO_COVER_TO_LAY_SQRT = this.DIST_TO_COVER_TO_LAY * this.DIST_TO_COVER_TO_LAY;
		this.MIN_CAN_LAY_DIST_SQRT = this.MIN_CAN_LAY_DIST * this.MIN_CAN_LAY_DIST;
		this.MAX_CAN_LAY_DIST_SQRT = this.MAX_CAN_LAY_DIST * this.MAX_CAN_LAY_DIST;
		this.DIST_ENEMY_CAN_LAY_SQRT = this.DIST_ENEMY_CAN_LAY * this.DIST_ENEMY_CAN_LAY;
	}

	// Token: 0x04001DBC RID: 7612
	[GAttribute4("Когда ложится проверяет может ли из это позиции стрелять в последнюю известную позицию врага. (Если нет то может ложится за углом и т.п.)")]
	public bool CHECK_SHOOT_WHEN_LAYING;

	// Token: 0x04001DBD RID: 7613
	[GAttribute4("Главный ограничитель на тайминги попытки проверки лечь")]
	public float DELTA_LAY_CHECK = 2f;

	// Token: 0x04001DBE RID: 7614
	[GAttribute4("Бот может встать только через Х после того как лег")]
	public float DELTA_GETUP = 2.7f;

	// Token: 0x04001DBF RID: 7615
	[GAttribute4("После того как встал опять лечь можно только через Х")]
	public float DELTA_AFTER_GETUP = 10f;

	// Token: 0x04001DC0 RID: 7616
	[GAttribute4("если бот пролежит Х сек то все точки страха обнулятся")]
	public float CLEAR_POINTS_OF_SCARE_SEC = 20f;

	// Token: 0x04001DC1 RID: 7617
	[GAttribute4("Если бот лежит больше Х то он встанет")]
	public float MAX_LAY_TIME = 35f;

	// Token: 0x04001DC2 RID: 7618
	[GAttribute4("Дельта проверки во время атаки: стоит ли ложится")]
	public float DELTA_WANT_LAY_CHECL_SEC = 5f;

	// Token: 0x04001DC3 RID: 7619
	[GAttribute4("Шанс лечь если все уловия выполнены")]
	public float ATTACK_LAY_CHANCE = 25f;

	// Token: 0x04001DC4 RID: 7620
	[GAttribute4("если до укрытия больше Х. одно из необходимых условий что бы лечь")]
	public float DIST_TO_COVER_TO_LAY = 3.5f;

	// Token: 0x04001DC5 RID: 7621
	[GAttribute4("если между землей и травой меньше Х то можно лечь")]
	public float DIST_TO_COVER_TO_LAY_SQRT;

	// Token: 0x04001DC6 RID: 7622
	[GAttribute4("если между землей и травой меньше Х то можно лечь")]
	public float DIST_GRASS_TERRAIN_SQRT = 0.16000001f;

	// Token: 0x04001DC7 RID: 7623
	[GAttribute4("Если враг подошел ближе чем Х то обнуляем все точки страха")]
	public float DIST_ENEMY_NULL_DANGER_LAY = 15f;

	// Token: 0x04001DC8 RID: 7624
	[GAttribute4("")]
	public float DIST_ENEMY_NULL_DANGER_LAY_SQRT;

	// Token: 0x04001DC9 RID: 7625
	[GAttribute4("Если враг ближе чем Х то пора вставать")]
	public float DIST_ENEMY_GETUP_LAY = 10f;

	// Token: 0x04001DCA RID: 7626
	[GAttribute4("")]
	public float DIST_ENEMY_GETUP_LAY_SQRT;

	// Token: 0x04001DCB RID: 7627
	[GAttribute4("Если враг ближе чем Х то запрещает ложится если есть видимый врга ближе чем Х")]
	public float DIST_ENEMY_CAN_LAY = 15f;

	// Token: 0x04001DCC RID: 7628
	[GAttribute4("")]
	public float DIST_ENEMY_CAN_LAY_SQRT;

	// Token: 0x04001DCD RID: 7629
	[GAttribute4("На Х умножается коэфициент разлета при прицеливание когда бот лежит.")]
	public float LAY_AIM = 0.6f;

	// Token: 0x04001DCE RID: 7630
	[GAttribute4("")]
	public float MIN_CAN_LAY_DIST_SQRT;

	// Token: 0x04001DCF RID: 7631
	[GAttribute4("Если точка напугания была дальше чем Х то бот может попытаться лечь")]
	public float MIN_CAN_LAY_DIST = 11f;

	// Token: 0x04001DD0 RID: 7632
	[GAttribute4("")]
	public float MAX_CAN_LAY_DIST_SQRT;

	// Token: 0x04001DD1 RID: 7633
	[GAttribute4("Если точка напугания была ближе чем Х то бот может попытаться лечь")]
	public float MAX_CAN_LAY_DIST = 200f;

	// Token: 0x04001DD2 RID: 7634
	[GAttribute4("Шанс лечь вместо того что бы убежать (0..100)")]
	public float LAY_CHANCE_DANGER = 40f;

	// Token: 0x04001DD3 RID: 7635
	[GAttribute4("")]
	public int DAMAGE_TIME_TO_GETUP = 3;

	// Token: 0x04001DD4 RID: 7636
	[GAttribute4("Будет ли бот вставать когда ему мешает повернуться рельеф")]
	public bool SHALL_GETUP_ON_ROTATE = true;

	// Token: 0x04001DD5 RID: 7637
	[GAttribute4("Может ли бот ложится без проверки")]
	public bool SHALL_LAY_WITHOUT_CHECK;

	// Token: 0x04001DD6 RID: 7638
	[GAttribute4("Запрещено ли ложится без наличия врага")]
	public bool IF_NO_ENEMY = true;

	// Token: 0x04001DD7 RID: 7639
	[GAttribute4("Вероятность того, что бот решит лечь, если находится в зоне поражения артиллерии")]
	public int SHALL_LAY_PROBABILTY_WHEN_ARTILLERY;
}
