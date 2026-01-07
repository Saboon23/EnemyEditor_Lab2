using System.Text.Json.Serialization;

namespace EnemyEditor
{
    public class CEnemyTemplate
    {
        // Поля для сохранения в JSON
        [JsonInclude] public string name;
        [JsonInclude] public string iconName;
        [JsonInclude] public int baseLife;
        [JsonInclude] public double lifeModifier;
        [JsonInclude] public int baseGold;
        [JsonInclude] public double goldModifier;
        [JsonInclude] public double spawnChance;

        // Пустой конструктор (обязателен)
        public CEnemyTemplate() { }

        // Основной конструктор
        public CEnemyTemplate(string name, string iconName, int baseLife, double lifeModifier, int baseGold, double goldModifier, double spawnChance)
        {
            this.name = name;
            this.iconName = iconName;
            this.baseLife = baseLife;
            this.lifeModifier = lifeModifier;
            this.baseGold = baseGold;
            this.goldModifier = goldModifier;
            this.spawnChance = spawnChance;
        }

        // Методы доступа (как в лабе)
        public string Name() => name;
        public string IconName() => iconName;
        public int BaseLife() => baseLife;
        public double LifeModifier() => lifeModifier;
        public int BaseGold() => baseGold;
        public double GoldModifier() => goldModifier;
        public double SpawnChance() => spawnChance;
    }
}