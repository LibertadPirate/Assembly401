using System;

// Token: 0x020004C6 RID: 1222
[Serializable]
public class BotGlobalPatrolSettings
{
	// Token: 0x06002911 RID: 10513 RVA: 0x0031A2B4 File Offset: 0x003184B4
	public BotGlobalPatrolSettings()
	{
		this.Update();
	}

	// Token: 0x06002912 RID: 10514 RVA: 0x00191F63 File Offset: 0x00190163
	public void Update()
	{
		this.MIN_DIST_TO_CLOSE_TALK_SQR = this.MIN_DIST_TO_CLOSE_TALK * this.MIN_DIST_TO_CLOSE_TALK;
	}

	// Token: 0x04001F1F RID: 7967
	[GAttribute4("Время которое бот проводит на точке для осмотра на обычном пути")]
	public float LOOK_TIME_BASE = 12f;

	// Token: 0x04001F20 RID: 7968
	[GAttribute4(" Время которое бот проводит на точки Резервного пути")]
	public float RESERVE_TIME_STAY = 72f;

	// Token: 0x04001F21 RID: 7969
	[GAttribute4(" Время которое бот проводит на точке лута Резервного пути")]
	public float RESERVE_LOOT_TIME_STAY = 15f;

	// Token: 0x04001F22 RID: 7970
	[GAttribute4("Дельта поиска длуга на резервном пути для душевной беседы")]
	public float FRIEND_SEARCH_SEC = 12f;

	// Token: 0x04001F23 RID: 7971
	[GAttribute4("Дельта фразы в беседе")]
	public float TALK_DELAY = 1.1f;

	// Token: 0x04001F24 RID: 7972
	[GAttribute4("Дельта на говорливость")]
	public float MIN_TALK_DELAY = 10f;

	// Token: 0x04001F25 RID: 7973
	[GAttribute4("Если друзей нет то будем говорить с такой дельтой")]
	public float TALK_DELAY_BIG = 15.1f;

	// Token: 0x04001F26 RID: 7974
	[GAttribute4("базовое время когда бот может решить сменить пути")]
	public float CHANGE_WAY_TIME = 125.1f;

	// Token: 0x04001F27 RID: 7975
	[GAttribute4("")]
	public float MIN_DIST_TO_CLOSE_TALK = 5f;

	// Token: 0x04001F28 RID: 7976
	[GAttribute4("Коэфициент на который режется дистанция в \"мирном\" режиме")]
	public float VISION_DIST_COEF_PEACE = 0.5f;

	// Token: 0x04001F29 RID: 7977
	[GAttribute4("")]
	public float MIN_DIST_TO_CLOSE_TALK_SQR;

	// Token: 0x04001F2A RID: 7978
	[GAttribute4("Шанс срезать путь при патрулировании")]
	public float CHANCE_TO_CUT_WAY_0_100 = 75f;

	// Token: 0x04001F2B RID: 7979
	[GAttribute4("Минимальный процент на который дистанци пути при патруле мб срезанна")]
	public float CUT_WAY_MIN_0_1 = 0.4f;

	// Token: 0x04001F2C RID: 7980
	[GAttribute4("Максимальный")]
	public float CUT_WAY_MAX_0_1 = 0.65f;

	// Token: 0x04001F2D RID: 7981
	[GAttribute4("Шанс сменить путь патрулирования")]
	public float CHANCE_TO_CHANGE_WAY_0_100 = 50f;

	// Token: 0x04001F2E RID: 7982
	[GAttribute4("Вероятность того что бот попытается сделать контрольный выстрел в тело врага")]
	public int CHANCE_TO_SHOOT_DEADBODY = 52;

	// Token: 0x04001F2F RID: 7983
	[GAttribute4("Время жизни подозрительной точки.")]
	public float SUSPETION_PLACE_LIFETIME = 7f;

	// Token: 0x04001F30 RID: 7984
	[GAttribute4("Через сколько времени если бот встал на резервный маршрут он попробует найти новый.")]
	public float RESERVE_OUT_TIME = 30f;

	// Token: 0x04001F31 RID: 7985
	[GAttribute4("Дистанция до срединной точки пути для резервных путей что бы путь можно было выбрать.")]
	public float CLOSE_TO_SELECT_RESERV_WAY = 25f;

	// Token: 0x04001F32 RID: 7986
	[GAttribute4("Если бот захочет выполнить запрос на предупреждение он должен быть ближе чем Х к цели по ОСИ Y - это для этажности, но если земля кривая то лучше ставить побольше.")]
	public float MAX_YDIST_TO_START_WARN_REQUEST_TO_REQUESTER = 4f;

	// Token: 0x04001F33 RID: 7987
	[GAttribute4("Если бот захочет выполнить запрос на предупреждение он должен быть ближе чем Х к цели по ОСИ Y - это для этажности, но если земля кривая то лучше ставить побольше. Только для друзей отряда")]
	public float MAX_YDIST_TO_START_WARN_REQUEST_TO_REQUESTER_ALLY = 4f;

	// Token: 0x04001F34 RID: 7988
	[GAttribute4("Может ли вставать на альтернативные пути")]
	public bool CAN_CHOOSE_RESERV;

	// Token: 0x04001F35 RID: 7989
	[GAttribute4("использует ли ТОЛЬКО на альтернативные пути")]
	public bool USE_ONLY_RESERV;

	// Token: 0x04001F36 RID: 7990
	[GAttribute4("Переодичность смены направления взгляда головы.")]
	public float HEAD_TURN_PERIOD_TIME = 2f;

	// Token: 0x04001F37 RID: 7991
	[GAttribute4("Переодичность смены направления взгляда головы.")]
	public float HEAD_FRONT_PERIOD_TIME = 13f;

	// Token: 0x04001F38 RID: 7992
	[GAttribute4("Шанс проиграть жест при встречи")]
	public float CHANCE_TO_PLAY_GESTURE_WHEN_CLOSE = 50f;

	// Token: 0x04001F39 RID: 7993
	[GAttribute4("Скорость поворота головы")]
	public float HEAD_TURN_SPEED = 41f;

	// Token: 0x04001F3A RID: 7994
	[GAttribute4("Угл поворота")]
	public float HEAD_ANG_ROTATE = 25f;

	// Token: 0x04001F3B RID: 7995
	[GAttribute4("Количество точек скопления лута, из которых бот выбирает случайную")]
	public int LOOT_PATROL_POTENTIAL_CLUSTERS_AMOUNT = 1;

	// Token: 0x04001F3C RID: 7996
	[GAttribute4("шанс сказать фразу во время приветствия")]
	public float CHANCE_TO_PLAY_VOICE_WHEN_CLOSE = 50f;

	// Token: 0x04001F3D RID: 7997
	[GAttribute4("")]
	public float GO_TO_NEXT_POINT_DELTA = 90f;

	// Token: 0x04001F3E RID: 7998
	[GAttribute4("")]
	public float GO_TO_NEXT_POINT_DELTA_RESERV_WAY = 15f;

	// Token: 0x04001F3F RID: 7999
	[GAttribute4("С какого расстояния ощущают труп")]
	public float DEAD_BODY_SEE_DIST = 50f;

	// Token: 0x04001F40 RID: 8000
	[GAttribute4("Если бот оказался дальше чем Х метров то он забудет о теле")]
	public float DEAD_BODY_LEAVE_DIST = 70f;

	// Token: 0x04001F41 RID: 8001
	[GAttribute4("Может ли бот смотреть на трупы в мирном режиме")]
	public bool CAN_LOOK_TO_DEADBODIES;

	// Token: 0x04001F42 RID: 8002
	[GAttribute4("Сколько бот будет делать PeacefulAction")]
	public float GESTURE_LENGTH = 2f;

	// Token: 0x04001F43 RID: 8003
	[GAttribute4("Надо ли остановиться для PeacefulAction")]
	public bool SHALL_STOP_IN_PEACEFUL_ACTION;

	// Token: 0x04001F44 RID: 8004
	[GAttribute4("Зафорсить ли оппонента на акшен")]
	public bool FORCE_OPPONENT_TO_PEAEFUL;

	// Token: 0x04001F45 RID: 8005
	[GAttribute4("Сколько секунд бот будет стоять на точке применения набора хирурга")]
	public float RESERVE_USE_SURGE_TIME_STAY = 40f;

	// Token: 0x04001F46 RID: 8006
	[GAttribute4("")]
	public bool RESERV_CAN_USE_MEDS;

	// Token: 0x04001F47 RID: 8007
	[GAttribute4("Надо ли остановиться для PeacefulAction")]
	public bool USE_PATROL_POINT_ACTION_MOVE_BY_RESERVE_WAY = true;

	// Token: 0x04001F48 RID: 8008
	[GAttribute4("Шанс начать использовать хир набор если бот смотрит на тело.")]
	public float USE_SURGIAL_KIT_OVER_THE_BODY_CAHNCE_100 = 50f;

	// Token: 0x04001F49 RID: 8009
	[GAttribute4("Шанс начать использовать хир набор второй раз если бот смотрит на тело.")]
	public float USE_SURGIAL_KIT_OVER_THE_BODY_SECOND_CAHNCE_100 = 50f;

	// Token: 0x04001F4A RID: 8010
	[GAttribute4("Если у фолловера стоит режим изди вместе с боссом то он задержится на Х")]
	public float FOLLOWER_START_MOVE_DELAY;

	// Token: 0x04001F4B RID: 8011
	[GAttribute4("Использование закешированных путей для патруля")]
	public bool USE_CHACHE_WAYS = true;

	// Token: 0x04001F4C RID: 8012
	[GAttribute4("Список вещей доступных для дропа")]
	public string ITEMS_TO_DROP = "";

	// Token: 0x04001F4D RID: 8013
	[GAttribute4("Шанс что бот побежит между точками на патруле если это предусмотрено другими условиями и бот использует кешированные маршруты")]
	public float SPRINT_BETWEEN_CACHED_POINTS = 55f;

	// Token: 0x04001F4E RID: 8014
	[GAttribute4("Базовая Переодичность проверки магазина")]
	public float CHECK_MAGAZIN_PERIOD = 30f;

	// Token: 0x04001F4F RID: 8015
	[GAttribute4("Переодичность с которой бот может есть/пить")]
	public float EAT_DRINK_PERIOD = 30f;

	// Token: 0x04001F50 RID: 8016
	[GAttribute4("")]
	public float WATCH_SECOND_WEAPON_PERIOD = 30f;

	// Token: 0x04001F51 RID: 8017
	[GAttribute4("")]
	public bool CAN_WATCH_SECOND_WEAPON;

	// Token: 0x04001F52 RID: 8018
	[GAttribute4("Базовое время осмотра трупа")]
	public float DEAD_BODY_LOOK_PERIOD = 17f;

	// Token: 0x04001F53 RID: 8019
	[GAttribute4("")]
	public bool CAN_HARD_AIM;

	// Token: 0x04001F54 RID: 8020
	[GAttribute4("")]
	public bool CAN_PEACEFUL_LOOK = true;

	// Token: 0x04001F55 RID: 8021
	[GAttribute4("")]
	public bool CAN_FRIENDLY_TILT;

	// Token: 0x04001F56 RID: 8022
	[GAttribute4("может ли бот жестикулировать")]
	public bool CAN_GESTUS = true;

	// Token: 0x04001F57 RID: 8023
	[GAttribute4("При рождении будет пытаться выбрать резервный путь")]
	public bool TRY_CHOOSE_RESERV_WAY_ON_START;

	// Token: 0x04001F58 RID: 8024
	[GAttribute4("")]
	public bool CAN_CHECK_MAGAZINE = true;

	// Token: 0x04001F59 RID: 8025
	[GAttribute4(" При поднятии предмета всегда отправлять в рюкзак или контейнер")]
	public bool PICKUP_ITEMS_TO_BACKPACK_OR_CONTAINER;

	// Token: 0x04001F5A RID: 8026
	public bool DO_RANDOM_DROP_ITEM;

	// Token: 0x04001F5B RID: 8027
	[GAttribute4("Диапазон времени, которое должно пройти после лутания для возможности лутаться в соледующий раз")]
	public float STAY_AFTER_LOOT_TIME_MIN = 20f;

	// Token: 0x04001F5C RID: 8028
	[GAttribute4("Диапазон времени, которое должно пройти после лутания для возможности лутаться в соледующий раз")]
	public float STAY_AFTER_LOOT_TIME_MAX = 40f;

	// Token: 0x04001F5D RID: 8029
	[GAttribute4("Боты используют реальный лутинг или его симуляцию")]
	public bool USE_REAL_LOOTING = true;

	// Token: 0x04001F5E RID: 8030
	[GAttribute4("Вероятность в процентах того, что бот дропнет вещь, которую он не стал брать из трупа. Больше = вероятнее.")]
	public float DEAD_BODY_DROP_ITEM_PROBABILITY = 50f;
}
