
using UnityEngine;

public class Battle : MonoBehaviour
{
    // Inspector에서 변경할 수 있는 필드
    public int heroHp = 100;
    public int heroAttack = 30;
    public int heroDefense = 10;

    public int monsterHp = 80;
    public int monsterAttack = 25;
    public int monsterDefense = 5;

    // 공격 함수
    void Attack(int turn, Fighter attacker, Fighter target)
    {
        // 1. 데미지 계산
        int damage = attacker.GetDamageTo(target);

        // 2. 상대방 체력 감소
        target.TakeDamage(damage);

        // 3. 전투 로그 출력
        Debug.Log(
            turn + " 턴: " + attacker.name +
            "의 공격 " + damage +
            ", " + target.name +
            " 체력 " + target.hp
        );
    }

    // 전투 시작
    [ContextMenu("전투")]
    void StartBattle()
    {
        // 1. 객체 두 개 만들기
        Fighter hero = new Fighter(
            "용사", heroHp, heroAttack, heroDefense
        );

        Fighter monster = new Fighter(
            "슬라임", monsterHp, monsterAttack, monsterDefense
        );

        // 2. 턴 설정
        int turn = 0;

        // 3. 둘 중 하나가 죽을 때까지 반복
        while (!hero.IsDead() && !monster.IsDead())
        {
            turn++;

            // 4. 용사 공격
            Attack(turn, hero, monster);

            // 슬라임이 죽었으면 반격하지 않음
            if (monster.IsDead())
            {
                break;
            }

            // 5. 슬라임 공격
            Attack(turn, monster, hero);
        }

        // 6. 승자와 턴 수 출력
        if (hero.IsDead())
        {
            Debug.Log(monster.name + " 승리 (" + turn + " 턴)");
        }
        else
        {
            Debug.Log(hero.name + " 승리 (" + turn + " 턴)");
        }
    }
}
