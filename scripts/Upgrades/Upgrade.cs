using Godot;
#region Interface
public interface Upgrade
{
    public int Level {get; set;}
    public string Title {get; set;} // no more than 15 char
    public string Description {get; set;} // no more than 30 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "";
        }
        else if (Level == 2)
        {
            Description = "";
        }        
        else if (Level == 3)
        {
            Description = "";
        }        
        else if (Level == 4)
        {
            Description = "";
        }        
        else if (Level == 5)
        {
            Description = "";
        }
        else if (Level == 6)
        {
            Description = "";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            
        }
        else if (Level == 2)
        {
            
        }        
        else if (Level == 3)
        {
            
        }        
        else if (Level == 4)
        {
            
        }        
        else if (Level == 5)
        {
            
        }
        else if (Level == 6)
        {
            
        }

        // Here is where we will do the thing
    }

}
#endregion
/**************************** Upgrade Classes ********************************/

#region MachineF
/**************************** Machine Gun Fighter ****************************/
public class MachineFighterUpgrade : Upgrade
{
    public int Level {get; set;} = 0;
    public string Title {get; set;} = "Fighter Machine Gun"; // no more than 15 char
    public string Description {get; set;} = "High Fire Rate, Low Damage"; // no more than 20 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 2)
        {
            Description = "+1 Projectile";
        }        
        else if (Level == 3)
        {
            Description = "Fire Rate Increase";
        }        
        else if (Level == 4)
        {
            Description = "20% Damage increase";
        }        
        else if (Level == 5)
        {
            Description = "Bullets Explode on Impact";
        }
        else if (Level == 6)
        {
            Description = "20% Explosion Radius Increase";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            // 20% damage increase
            Global.Instance.BulDmgMachineFighter = (Global.Instance.BulDmgMachineFighter * 0.2f )+ Global.Instance.BulDmgMachineFighter;
        }
        else if (Level == 2)
        {
            // This one makes it so the MG shoots an additional projectile
            Global.Instance.MachineFighterUpgrade = true;
        }        
        else if (Level == 3)
        {
            // Fire Rate increase
            Global.Instance.FireRateMachineFighter = 0.1f;
        }        
        else if (Level == 4)
        {
            // Damage increase
            Global.Instance.BulDmgMachineFighter = (Global.Instance.BulDmgMachineFighter * 0.2f )+ Global.Instance.BulDmgMachineFighter;
        }        
        else if (Level == 5)
        {
            // Bullet explosion functionality
            Global.Instance.MachineFighterBulletExplosion = true;
        }
        else if (Level == 6)
        {
            // Explosion radius increased
            Global.Instance.MachineFighterBulletExplosionRadiusIncrease = true;
        }

        // Here is where we will do the thing
    }
}
#endregion
#region MachineT
/**************************** Machine Gun Tower ****************************/
public class MachineTowerUpgrade : Upgrade
{
    public int Level {get; set;} = 0;
    public string Title {get; set;} = "Tower Machine Gun"; // no more than 15 char
    public string Description {get; set;} = "High Fire Rate, Low Damage"; // no more than 20 char
    public TextureRect Icon {get; set;}
    public void GetDescription()
    {
        if (Level == 1)
        {
            Description = "20% Damage increase";
        }
        else if (Level == 2)
        {
            Description = "+1 Projectile";
        }        
        else if (Level == 3)
        {
            Description = "Fire Rate Increase";
        }        
        else if (Level == 4)
        {
            Description = "20% Damage increase";
        }        
        else if (Level == 5)
        {
            Description = "Bullets Explode on Impact";
        }
        else if (Level == 6)
        {
            Description = "20% Explosion Radius Increase";
        }
    }
    public void ApplyUpgrade()
    {
        if (Level == 1)
        {
            // 20% damage increase
            Global.Instance.BulDmgMachineTower = (Global.Instance.BulDmgMachineTower * 0.2f )+ Global.Instance.BulDmgMachineTower;
        }
        else if (Level == 2)
        {
            // This one makes it so the MG shoots an additional projectile
            Global.Instance.MachineTowerUpgrade = true;
        }        
        else if (Level == 3)
        {
            // FireRateIncrease
            Global.Instance.FireRateMachineTower = 0.1f;
        }        
        else if (Level == 4)
        {
            // Damage increase
            Global.Instance.BulDmgMachineTower = (Global.Instance.BulDmgMachineTower * 0.2f )+ Global.Instance.BulDmgMachineTower;
        }        
        else if (Level == 5)
        {
            // Bullet explosion functionality
            Global.Instance.MachineTowerBulletExplosion = true;
        }
        else if (Level == 6)
        {
            // Explosion radius increased
            Global.Instance.MachineTowerBulletExplosionRadiusIncrease = true;
        }

        // Here is where we will do the thing
    }
}
#endregion

