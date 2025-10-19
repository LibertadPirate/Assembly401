using System;

// Token: 0x020004C2 RID: 1218
[Serializable]
public class BotGlobalsMoveSettings
{
	// Token: 0x06002909 RID: 10505 RVA: 0x00319B88 File Offset: 0x00317D88
	public BotGlobalsMoveSettings()
	{
		this.Update();
	}

	// Token: 0x0600290A RID: 10506 RVA: 0x00319CB8 File Offset: 0x00317EB8
	public void Update()
	{
		this.DIST_TO_CAN_CHANGE_WAY_SQR = this.DIST_TO_CAN_CHANGE_WAY * this.DIST_TO_CAN_CHANGE_WAY;
		this.DIST_TO_START_RAYCAST_SQR = this.DIST_TO_START_RAYCAST * this.DIST_TO_START_RAYCAST;
		this.BASE_SQRT_START_SERACH = this.BASE_START_SERACH * this.BASE_START_SERACH;
		this.FAR_DIST_SQR = this.FAR_DIST * this.FAR_DIST;
	}

	// Token: 0x04001E76 RID: 7798
	[GAttribute4("degree per second")]
	public float BASE_ROTATE_SPEED = 270f;

	// Token: 0x04001E77 RID: 7799
	[GAttribute4("Дистанция меньше которой бот считает что он пришел в точку назначения")]
	public float REACH_DIST = 0.5f;

	// Token: 0x04001E78 RID: 7800
	[GAttribute4("Дистанция меньше которой бот считает что он пришел в точку назначения при беге")]
	public float REACH_DIST_RUN = 1f;

	// Token: 0x04001E79 RID: 7801
	[GAttribute4("Дистанция на которой бот начинает замедлятся когда приближается к точке конц маршрута")]
	public float START_SLOW_DIST = 1.5f;

	// Token: 0x04001E7A RID: 7802
	[GAttribute4("Если не было указано чо надозамедлятся в конце то коэфиц замедления такой")]
	public float BASESTART_SLOW_DIST = 1.1f;

	// Token: 0x04001E7B RID: 7803
	[GAttribute4("Коэфициент замедления")]
	public float SLOW_COEF = 7f;

	// Token: 0x04001E7C RID: 7804
	[GAttribute4("Дистанция на которой")]
	public float DIST_TO_CAN_CHANGE_WAY = 8f;

	// Token: 0x04001E7D RID: 7805
	[GAttribute4("Дистанция с которой начинаются попытки увидеть точку опастности")]
	public float DIST_TO_START_RAYCAST = 15f;

	// Token: 0x04001E7E RID: 7806
	[GAttribute4("Базовый радиус круга поиска точек укрытия для продвижения к точке апостности")]
	public float BASE_START_SERACH = 35f;

	// Token: 0x04001E7F RID: 7807
	[GAttribute4("Частота перерасчета пути то точки назначения")]
	public float UPDATE_TIME_RECAL_WAY = 4f;

	// Token: 0x04001E80 RID: 7808
	[GAttribute4("Дистанция до точки что бы начать бежать к ней")]
	public float FAR_DIST = 4f;

	// Token: 0x04001E81 RID: 7809
	[GAttribute4("    public float NEAR_DIST_SQR;")]
	public float FAR_DIST_SQR;

	// Token: 0x04001E82 RID: 7810
	[GAttribute4("")]
	public float DIST_TO_CAN_CHANGE_WAY_SQR;

	// Token: 0x04001E83 RID: 7811
	[GAttribute4("")]
	public float DIST_TO_START_RAYCAST_SQR;

	// Token: 0x04001E84 RID: 7812
	[GAttribute4("")]
	public float BASE_SQRT_START_SERACH;

	// Token: 0x04001E85 RID: 7813
	[GAttribute4("Если точка до который идет меьше чем Х по У то она срежется до 0")]
	public float Y_APPROXIMATION = 0.7f;

	// Token: 0x04001E86 RID: 7814
	[GAttribute4("по бот идет и если время видения последнего места врага то меньше Х то он будет смотреть туда")]
	public float DELTA_LAST_SEEN_ENEMY = 20f;

	// Token: 0x04001E87 RID: 7815
	[GAttribute4("если новое укрыти которое нашел бот ближе чем Х то бт ужэе счиатет что он в укрытии")]
	public float REACH_DIST_COVER = 2f;

	// Token: 0x04001E88 RID: 7816
	[GAttribute4(" Если бот бежит к точке то если до дистанции было меньше чем Х то бот перейдет на шаг")]
	public float RUN_TO_COVER_MIN = 4f;

	// Token: 0x04001E89 RID: 7817
	[GAttribute4("Вероятность того что бот будет бегать когда у него закончатся патроны и он вне укрытия")]
	public float CHANCE_TO_RUN_IF_NO_AMMO_0_100 = 100f;

	// Token: 0x04001E8A RID: 7818
	[GAttribute4("Если я не вижу врага то я буду убегать если у меня состояние Ambush")]
	public bool RUN_IF_CANT_SHOOT;

	// Token: 0x04001E8B RID: 7819
	[GAttribute4("Бежать можно если враг дальше чем Х метров")]
	public float RUN_IF_GAOL_FAR_THEN = 15f;

	// Token: 0x04001E8C RID: 7820
	[GAttribute4("Через сколько секунд после начала движения со стрельбой будет совершена проверка на возможность убежать")]
	public float SEC_TO_CHANGE_TO_RUN = 3f;

	// Token: 0x04001E8D RID: 7821
	[GAttribute4("")]
	public bool ETERNITY_STAMINA;

	// Token: 0x04001E8E RID: 7822
	public bool STOP_SPRINT_AT_TREE = true;

	// Token: 0x04001E8F RID: 7823
	[GAttribute4("Сколько ждать анимации двери")]
	public float WAIT_DOOR_OPEN_SEC = 2.5f;

	// Token: 0x04001E90 RID: 7824
	[GAttribute4("Шанс на открывание двери с ноги    ")]
	public float BREACH_CHANCE_100 = 40f;

	// Token: 0x04001E91 RID: 7825
	[GAttribute4("Скорость первого поворота при менее 90 градусов")]
	public float FIRST_TURN_SPEED = 160f;

	// Token: 0x04001E92 RID: 7826
	[GAttribute4("Скорость первого поворота при более 90 градусов")]
	public float FIRST_TURN_BIG_SPEED = 320f;

	// Token: 0x04001E93 RID: 7827
	[GAttribute4("Скорость поворота при спринте")]
	public float TURN_SPEED_ON_SPRINT = 200f;

	// Token: 0x04001E94 RID: 7828
	[GAttribute4("Отключает переделку пути в зиг-заг")]
	public bool NO_ZIG_ZAG;

	// Token: 0x04001E95 RID: 7829
	[GAttribute4("может ли спринтовать когда идет в ноде GoToSomepoint")]
	public bool CAN_SPRINT_GO_TO_SOME_POINT = true;

	// Token: 0x04001E96 RID: 7830
	[GAttribute4("до какой дистанции может спринтовать")]
	public float DIST_SPRINT_GO_TO_SOME_POINT = 5f;

	// Token: 0x04001E97 RID: 7831
	[GAttribute4("Мили атака в зиг заге")]
	public bool MELEE_ATTACK_ZIG_ZAG;

	// Token: 0x04001E98 RID: 7832
	[GAttribute4("Мили атака будт реже пересчитывать путь")]
	public bool MELEE_ATTACK_OPTIMIZE;
}
