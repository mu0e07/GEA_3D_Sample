
public class Fighter
{
    // 필드
    public string name;
    public int hp;
    public int attack;
    public int defense;

    // 생성자
    public Fighter(string name, int hp, int attack, int defense)
    {
        this.name = name;
        this.hp = hp;
        this.attack = attack;
        this.defense = defense;
    }

    // 공격 데미지 계산
    public int GetDamageTo(Fighter target)
    {
        int damage = attack - target.defense;

        if (damage < 1)
        {
            damage = 1;
        }

        return damage;
    }

    // 데미지 받기
    public void TakeDamage(int damage)
    {
        hp -= damage;

        if (hp < 0)
        {
            hp = 0;
        }
    }

    // 사망 확인
    public bool IsDead()
    {
        return hp <= 0;
    }
}
