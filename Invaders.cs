using Raylib_CsLo;
using static System.Runtime.InteropServices.JavaScript.JSType;
public class Program{
    public static void Main(string[] args){
        Game SpaceInvaders = new Game();
        SpaceInvaders.Run();
    }
}
class Game{
    enum GameState{
        Start,
        Play,
        EndScreen
    }
    bool gameWin = false;   
    bool gameLose = false;

    const int screenWidth = 1600;
    const int screenHeight = 900;

    Player player;
    Player shield;
    SpriteRenderer sr;
    EnemyFormation formation;

    Sound enemyDeath = new();
    Sound enemyHit = new();
    Sound enemyShoot = new();
    Sound lose = new();
    Sound playerHit = new();
    Sound playerShoot = new();
    Sound shieldHit = new();
    Sound win = new();

    Texture player_tex = new();
    Texture player_bullet = new();
    Texture enemy_tex = new(); 
    Texture enemy_bullet = new();
    public void Run()
    {
        Raylib.InitWindow(screenWidth, screenHeight, "Space invaders");
        Raylib.SetTargetFPS(60);
        Raylib.InitAudioDevice();
        string filePath = "C:\\Users\\s2101028\\Documents\\Space-Invaders\\data\\";
        //Sound
        enemyDeath = Raylib.LoadSound(filePath + "audio\\enemyDeath.wav");
        enemyHit = Raylib.LoadSound(filePath + "audio\\enemyHit.wav");
        enemyShoot = Raylib.LoadSound(filePath + "audio\\enemyShoot.wav");
        lose = Raylib.LoadSound(filePath + "audio\\loseSound.wav");
        playerHit = Raylib.LoadSound(filePath + "audio\\playerHit.wav");
        playerShoot = Raylib.LoadSound(filePath + "audio\\playerShoot.wav");
        shieldHit = Raylib.LoadSound(filePath + "audio\\shieldHit.wav");
        win = Raylib.LoadSound(filePath + "audio\\winSound.wav");

        //Texture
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

        while (!Raylib.WindowShouldClose()){
            GameLoop();
        }

        Raylib.UnloadSound(playerShoot);
        Raylib.CloseAudioDevice();
        Raylib.CloseWindow();
    }
    GameState state;
    public void GameLoop(){
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Raylib.BLACK);
        switch (state){
            case GameState.Start:
                UpdateStart();
                DrawStartScreen();
            break;

            case GameState.Play:
                UpdateGame();
                DrawGame();
                break;

            case GameState.EndScreen:
                UpdateEndScreen();
                DrawEndScreen();
                break;
        }
        Raylib.EndDrawing();
    }
    //Start
    void UpdateStart(){
        if (Raylib.IsKeyDown(KeyboardKey.KEY_ENTER)) 
        {
            state = GameState.Play;
        }
    }
    void DrawStartScreen(){
        Raylib.DrawText("SPACE INVADERS", 50, 100, 160, Raylib.BLUE);
        Raylib.DrawText("Press enter to start.",670, 300, 20, Raylib.GRAY);
    }
    //Game
    void DrawGame(){
        Raylib.ClearBackground(Raylib.BLACK);
        
        ScoreManager.Instance.DrawScore();
        //Bullets
        foreach (Bullet b in player.playerBullets){
            if (!b.isActive) { continue; }
            sr.Draw(player_bullet, b.pos, Bullet.size);
        }
        foreach(Enemy enemy in formation.enemies){
            foreach (Bullet b in enemy.enemyBullets){
                if (!b.isActive) { continue; }
                sr.Draw(enemy_bullet, b.pos, Bullet.size);

                Raylib.DrawRectangleV(b.pos, Bullet.size, Raylib.RED);
            }
        }
        //Enemy
        foreach (Enemy enemy in formation.enemies) {
            if (!enemy.isActive) { continue; }
            sr.Draw(enemy_tex, enemy.pos, enemy.size);
        }
        //Player
        if (shield.isActive) {
            Raylib.DrawRectangleV(shield.pos, shield.size, Raylib.BLUE);
        }
        if (player.isActive) {
            sr.Draw(player_tex, player.pos, player.size);
        }
    }
    void UpdateGame(){
        //Player
        UpdatePlayer();

        //Enemy
        UpdateEnemy();

        //Bullets
        MoveBullets();
        EnemyBulletCollision();
        PlayerBulletCollision();
        //ScoreManager
        ScoreManager.Instance.UpdateScoreManager();
        GameEnd();
    }
    /// <summary>
    /// Called at the end of the Update() -loop.
    /// Determines if game is won or lost.
    /// </summary>
    void GameEnd(){
        if (player.hp == 0){
            gameLose = true;
            Raylib.PlaySound(lose);
            state = GameState.EndScreen;
        }
        if (formation.enemies.All(enemy => !enemy.isActive)){
            gameWin = true;
            Raylib.PlaySound(win);
            state = GameState.EndScreen;
        }
    }
    //EndScreen
    void UpdateEndScreen(){
        if (Raylib.IsKeyPressed(KeyboardKey.KEY_ENTER)){
            GameReset();
            state = GameState.Play;
        }
    }
    /// <summary>
    /// Called at the end of the game (win or lose)
    /// Writes text depending on the game state and restarts game.
    /// </summary>
    void DrawEndScreen(){
        Color color = Raylib.WHITE;
        string text = "";
        string restartText = "Press enter to restart";
        string scoreText = "Final Score:" + ScoreManager.Instance.TotalScore();

        int textFontSize = 80;
        int rtFontSize = 25;
        int stFontSize = 25;
        
        if (gameWin){
            text = "You win!";
            color = Raylib.LIME;
        }
        else if (gameLose){
            text = "You lose!";
            color = Raylib.RED;
        }
        int textWidth = Raylib.MeasureText(text, textFontSize);
        int rt_Width = Raylib.MeasureText(restartText, rtFontSize);
        int st_Width = Raylib.MeasureText(scoreText, stFontSize);

        Raylib.DrawText(text, (screenWidth-textWidth)/2, 300, textFontSize, color);
        //Restart text
        Raylib.DrawText(restartText, (screenWidth-rt_Width)/2, 380, rtFontSize, Raylib.WHITE);    
        //Score text
        Raylib.DrawText(scoreText,(screenWidth-st_Width)/2, 425, stFontSize, Raylib.WHITE);
        }

    void UpdatePlayer()
    {
        player.KeyboardInputs();
        shield.KeyboardInputs();

        if (!player.CanShoot()) { return; }

        if (!Raylib.IsSoundPlaying(playerShoot)) {
            Raylib.PlaySound(playerShoot);
        }
        foreach(float X_offset in GetBulletPositions(1, Bullet.size.X, player.rect.width))
        {
            Bullet bullet = GetOrCreateBullet(player.playerBullets);
            bullet.Reactivate(new(player.pos.X + X_offset, player.pos.Y));
        }

        player.OutOfBounds(screenHeight, screenWidth);
        shield.OutOfBounds(screenHeight, screenWidth);
    }
    void UpdateEnemy(){
        formation.Move();

        foreach (Enemy enemy in formation.enemies){
            if (!enemy.CanShoot() || !enemy.isActive) { continue; }
            Raylib.PlaySound(enemyShoot);
            foreach (float X_offset in GetBulletPositions(1, Bullet.size.X, enemy.rect.width)){
                Bullet bullet = GetOrCreateBullet(enemy.enemyBullets);
                bullet.Reactivate(new(enemy.pos.X + X_offset, enemy.pos.Y));
            }
        }
    }
    /// <summary>
    /// Called in the Update() loop
    /// Checks if players fired bullets hit enemy.
    /// </summary>
    void PlayerBulletCollision(){
        foreach (Bullet b in player.playerBullets)        {
            foreach (Enemy enemy in formation.enemies){
                if (!enemy.isActive) { continue; }
                if (b.CheckCollision(enemy.rect)){
                    enemy.TakeDamage(100);
                    Raylib.PlaySound(enemyDeath);
                }
                if (!enemy.isActive){
                    ScoreManager.Instance.OnEnemyDie();
                    Raylib.PlaySound(enemyDeath);
                }
            }
        }
    }
    /// <summary>
    /// Called in the Update() loop
    /// Checks if enemy fired bullets hit shield or player.
    /// </summary>
    void EnemyBulletCollision(){
        foreach (Enemy enemy in formation.enemies){
            foreach (Bullet b in enemy.enemyBullets){
                if (b.CheckCollision(shield.rect) && shield.isActive){
                    shield.TakeDamage(50);
                    Raylib.PlaySound(shieldHit);
                }
                if (b.CheckCollision(player.rect) && !shield.isActive){
                    player.TakeDamage(25);
                    Raylib.PlaySound(playerHit);
                }
            }
        }
    }
    /// <summary>
    /// Called in the Update() loop.
    /// Move player bullets up and enemies bullets down
    /// </summary>
    void MoveBullets(){
        foreach (Bullet b in player.playerBullets){
            b.Move(-1, 0);
        }
        foreach(Enemy enemy in formation.enemies){
            foreach (Bullet b in enemy.enemyBullets){
                b.Move(1, screenHeight);
            }
        }
    }
    /// <summary>
    /// Calculates offsets for the X axis (from the left edge of an entity) for the bullets to be spaced evenly.
    /// </summary>
    /// <param name="bulletAmount">Number of offsets returned</param>
    /// <param name="bulletWidth">Width of a single bullet</param>
    /// <param name="width">Width of a rectangle</param>
    /// <returns>An array of offsets to place bullets on the X-axis. Spaced evenly on the width of the rectangle </returns>
    float[] GetBulletPositions(int bulletAmount, float bulletWidth, float width){
        float[] offsets = new float[bulletAmount];

        float avaibleWidth = width - (bulletAmount * bulletWidth);
        float gapWidth = avaibleWidth / (bulletAmount + 1);

        for (int i = 0; i < bulletAmount; i++)
        {
            offsets[i] = (i + 1) * gapWidth;
        }

        return offsets;
    }
    /// <summary>
    /// get's the first inactive bullet or, creates a new bullet if inactive bullet's don't exist in the list and add it to the list
    /// </summary>
    /// <param name="list">list of bullet's</param>
    /// <return> a bullet that is inactive or just created</return>
    Bullet GetOrCreateBullet(List<Bullet> list)
    {
        Bullet bullet = list.FirstOrDefault(bullet => !bullet.isActive);
        if (bullet == null)
        {
            bullet = new Bullet();
            list.Add(bullet);
        }
        return bullet;
    }
     /// <summary>
     /// Called in EndScreen to restart game.
     /// Resets all variables to initial values.
     /// </summary>
    void GameReset(){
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
}
public class Utils{
    public static float Timer(ref float time)
    {
        if(time > 0)
        {
            time -= 0.1f;
        }
        return time;
    }
}