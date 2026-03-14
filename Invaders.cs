using Raylib_CsLo;
using Raylib_CsLo.InternalHelpers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
public class Program
{
    public static void Main(string[] args)
    {
        Game SpaceInvaders = new Game();
        SpaceInvaders.Run();
    }
}
class Game
{
    bool gameWin = false;   
    bool gameLose = false;  

    const int screenWidth = 1600;
    const int screenHeight = 900;

    Player player;
    Player shield;

    SpriteRenderer sr;
    EnemyFormation formation;

    Texture player_tex = new();
    Texture player_bullet = new();
    Texture enemy_tex = new(); 
    Texture enemy_bullet = new();
    public void Run()
    {
        Raylib.InitWindow(screenWidth, screenHeight, "Space invaders");
        Raylib.SetTargetFPS(60);

        player_tex = Raylib.LoadTexture("C:\\Users\\s2101028\\Documents\\Space-Invaders\\bin\\Debug\\net8.0\\data\\images\\player.png");
        player_bullet = Raylib.LoadTexture("C:\\Users\\s2101028\\Documents\\Space-Invaders\\bin\\Debug\\net8.0\\data\\images\\playerBullet.png");
        enemy_tex = Raylib.LoadTexture("C:\\Users\\s2101028\\Documents\\Space-Invaders\\bin\\Debug\\net8.0\\data\\images\\enemy.png");
        enemy_bullet = Raylib.LoadTexture("C:\\Users\\s2101028\\Documents\\Space-Invaders\\bin\\Debug\\net8.0\\data\\images\\enemyBullet.png");

        shield = new()
        {
            hp = 50,
            pos = new(760, 775),
            size = new(80, 10)
        };
        player = new()
        {
            hp = 100,
            pos = new(760, 800),
            size = new(80, 80)
        };

        sr = new SpriteRenderer();
                
        formation = new EnemyFormation();
        formation.Formation();

        while (!Raylib.WindowShouldClose())
        {
            Update();
            Draw();
        }
        Raylib.CloseWindow();
    }
    private void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Raylib.BLACK);

        //Score
        ScoreManager.Instance.DrawScore();
        
        //Bullets
        foreach (Bullet b in player.playerBullets){
            if (!b.isBullet) { continue; }
            sr.Draw(player_bullet, b.pos, b.size);
            //Raylib.DrawRectangleV(b.pos, b.size, Raylib.YELLOW);
        }
        foreach(Enemy enemy in formation.enemies){
            foreach (Bullet b in enemy.enemyBullets){
                if (!b.isBullet) { continue; }
                sr.Draw(enemy_bullet, b.pos, b.size);

                Raylib.DrawRectangleV(b.pos, b.size, Raylib.RED);
            }
        }
        //Enemy
        foreach (Enemy enemy in formation.enemies) {
            if (!enemy.isEnemy) { continue; }
            sr.Draw(enemy_tex, enemy.pos, enemy.size);

            //Raylib.DrawRectangleV(enemy.pos, enemy.size, Raylib.YELLOW);
        }

        //Player
        if (shield.isActive) {
            Raylib.DrawRectangleV(shield.pos, shield.size, Raylib.BLUE);
        }
        sr.Draw(player_tex, player.pos, player.size);

        //Raylib.DrawRectangleV(player.pos, player.size, Raylib.DARKBLUE);

        EndScreen();
        Raylib.EndDrawing();
    }
    private void Update()
    {
        //Player
        UpdatePlayer();

        //Enemy
        UpdateEnemy();
        
        //Bullets
        MoveBullet();
        BulletCollision();
        //ScoreManager
        ScoreManager.Instance.UpdateScoreManager();

        GameState();
    }
    void UpdatePlayer()
    {
        player.KeyboardInputs();
        shield.KeyboardInputs();

        if (!player.CanShoot()) { return; }
        foreach(float X_offset in GetBulletPositions(6, player.rect))
        {
            Bullet bullet = GetOrCreateBullet(player.playerBullets);
            bullet.Reactivate(new(bullet.pos.X + X_offset, bullet.pos.Y));
        }

        player.OutOfBounds(screenHeight, screenWidth);
        shield.OutOfBounds(screenHeight, screenWidth);
    }
    void UpdateEnemy()
    {
        formation.Move();        
        foreach (Enemy enemy in formation.enemies)
        {
            
        }
    }
    void MoveBullet()
    {
        //Move player bullets
        foreach (Bullet b in player.playerBullets){
            b.Move(-1, 0);
        }
        //Move enemy bullets
        foreach(Enemy enemy in formation.enemies){
            foreach (Bullet b in enemy.enemyBullets){
                b.Move(1, screenHeight);
            }
        }
    }
    void BulletCollision()
    {
        //Check if playerBullets collide with enemies
        foreach (Bullet b in player.playerBullets){
            foreach (Enemy enemy in formation.enemies){
                if (!enemy.isEnemy) { continue; }
                if (b.CheckCollision(enemy.Rect)){
                    enemy.TakeDamage(50);
                }
                if (enemy.hp <= 0) {
                    enemy.Die();
                }
            }
        }
        //Check if enemyBullets collide with player
        /*foreach (Enemy enemy in formation.enemies){
            foreach (Bullet b in enemy.enemyBullets){
                if (b.CheckCollision(shield.rect)){
                    shield.TakeDamage(25);
                    if (shield.hp == 0) {
                        shield.isActive = false;
                    }
                }
                if (b.CheckCollision(player.rect) && !shield.isActive){
                    player.TakeDamage(25);
                }
            }
        }*/
    }
    float[] GetBulletPositions(float bulletWidth, Rectangle rectangle)
    {
        int bulletamount = 1; // Max 3
        float[] offsets = new float[bulletamount];

        float avaibleWidth = rectangle.width - (bulletamount * bulletWidth);
        float gapWidth = avaibleWidth / (bulletamount + 1);

        for (int i = 0; i < bulletamount; i++)
        {
            offsets[i] = (i + 1) * gapWidth;
        }

        return offsets;
    }
    Bullet GetOrCreateBullet(List<Bullet> list)
    {
        Bullet bullet = list.FirstOrDefault(bullet => !bullet.isBullet);
        if (bullet == null)
        {
            bullet = new Bullet
            {
                pos = new(player.pos.X, player.pos.Y),
                size = new(6, 18),
                speed = 10,
            };
            list.Add(bullet);
        }
        return bullet;
    }
    //game end logic
    void GameReset()
    {
        gameWin = false;
        gameLose = false;

        player.isActive = true;
        player.pos = new(760, 800);
        player.hp = 100;

        shield.isActive = true;
        shield.pos = new(760, 775);
        shield.hp = 50;

        formation.enemies.Clear();
        formation.Formation();
        
        ScoreManager.Instance.ResetTotalScore();
    }
    void GameState()
    {
        if(player.hp == 0){
            gameLose = true;
        }
        else if (formation.enemies.All(enemy => !enemy.isEnemy)){
            gameWin = true;
        }
    }
    void EndScreen()
    {
        if (gameWin == false && gameLose == false) { return; }

        Color color = Raylib.WHITE;
        string text = "";
        int fontSize = 50;
        
        string restartText = "Press enter to restart";
        int restart_fontSize = 10;
        int restart_textWidth = Raylib.MeasureText(restartText, restart_fontSize);

        if (gameWin){
            text = "YOU WIN!";
            color = Raylib.LIME;
        }
        else if (gameLose){
            text = "YOU LOSE!";
            color = Raylib.RED;
        }
        int textWidth = Raylib.MeasureText(text, fontSize);
        Raylib.DrawText(text, (screenWidth - textWidth) /2, 400, fontSize, color);
        
        Raylib.DrawText(restartText,(screenWidth-restart_textWidth)/2, 450, restart_fontSize, Raylib.WHITE);
        if (Raylib.IsKeyPressed(KeyboardKey.KEY_ENTER)){
            GameReset();
        }
    }
}
public class Utils
{
    public static float Timer(ref float time)
    {
        if(time > 0)
        {
            time -= 0.1f;
        }
        return time;
    }
}