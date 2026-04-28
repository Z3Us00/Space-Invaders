using Raylib_CsLo;
using System.Numerics;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;
public class Program{
    public static void Main(string[] args){
        Game SpaceInvaders = new Game();
        SpaceInvaders.Run();
    }
}
class Game{
    const int screenWidth = 800;
    const int screenHeight = 450;

    int game_width;
    int game_height;
    RenderTexture game_screen;
    float resize = MathF.Min(screenWidth / 1600f, screenHeight/ 900f);

    Player player;
    Player shield;
    SpriteRenderer sr;
    EnemyFormation formation;

    //Sound
    Sound enemyDeath;
    Sound enemyHit;
    Sound enemyShoot;
    Sound lose;
    Sound playerHit;
    Sound playerShoot;
    Sound shieldHit;
    Sound win;

    //Texture
    Texture player_tex;
    Texture player_bullet;
    Texture enemy_tex; 
    Texture enemy_bullet;
    enum GameState{
        Start,
        Play,
        EndScreen
    }
    GameState state;
    public enum InputSystem
    {
        keyBoard,
        Mouse
    }
    InputSystem input;
    
    bool gameWin = false;
    bool gameLose = false;
    public void Run()
    {
        Init();
        while (!Raylib.WindowShouldClose()){
            if (Raylib.IsKeyPressed(KeyboardKey.KEY_F11)){
                WindowRescale();
            }
            GameLoop();
        }
        CleanUp();
        Raylib.CloseWindow();
    }
    public void Init()
    {
        Raylib.InitWindow(screenWidth, screenHeight, "Space invaders");
        Raylib.SetWindowState(ConfigFlags.FLAG_WINDOW_RESIZABLE);
        game_width = 480;
        game_height = 270;
        game_screen = Raylib.LoadRenderTexture(game_width, game_height);
        Raylib.SetTextureFilter(game_screen.texture, TextureFilter.TEXTURE_FILTER_BILINEAR);
        Raylib.SetWindowMinSize(game_width,game_height);
        Raylib.SetTargetFPS(60);
        Raylib.InitAudioDevice();

        state = GameState.Start;
        //Sounds
        enemyDeath = Raylib.LoadSound("data\\audio\\enemyDeath.wav");
        enemyHit = Raylib.LoadSound("data\\audio\\enemyHit.wav");
        enemyShoot = Raylib.LoadSound("data\\audio\\enemyShoot.wav");
        lose = Raylib.LoadSound("data\\audio\\loseSound.wav");
        playerHit = Raylib.LoadSound("data\\audio\\playerHit.wav");
        playerShoot = Raylib.LoadSound("data\\audio\\playerShoot.wav");
        shieldHit = Raylib.LoadSound("data\\audio\\shieldHit.wav");
        win = Raylib.LoadSound("data\\audio\\winSound.wav");
        //Textures
        player_tex = Raylib.LoadTexture("data\\images\\player.png");
        player_bullet = Raylib.LoadTexture("data\\images\\playerBullet.png");
        enemy_tex = Raylib.LoadTexture("data\\images\\enemy.png");
        enemy_bullet = Raylib.LoadTexture("data\\images\\enemyBullet.png");
    }
    void WindowRescale()
    {
        Raylib.BeginTextureMode(game_screen);
        DrawGame();

        Raylib.EndTextureMode();

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Raylib.DARKGRAY);
        int draw_width = Raylib.GetScreenWidth();
        int draw_height = Raylib.GetScreenHeight();
        float scale = Math.Min((float)draw_width / game_width, (float)draw_height / game_height);
        
        Rectangle source = new Rectangle(0.0f, 0.0f,
                game_screen.texture.width,
                game_screen.texture.height * -1.0f);
        
        Rectangle destination = new Rectangle(
                (draw_width - (float)game_width * scale) * 0.5f,
                (draw_height - (float)game_height * scale) * 0.5f,
                game_width * scale,
                game_height * scale);
        
        Raylib.DrawTexturePro(game_screen.texture,
                source, destination,
                new Vector2(0, 0), 0.0f, Raylib.WHITE);

        Raylib.EndDrawing();
    }
    public void GameLoop(){
        switch (state){
            case GameState.Start:
                UpdateGameState();
                
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Raylib.BLACK);
                DrawStartScreen();
                
                Raylib.EndDrawing();
            break;

            case GameState.Play:
                UpdateGame();
                
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Raylib.BLACK);
                DrawGame();
                
                Raylib.EndDrawing();
                break;

            case GameState.EndScreen:
                UpdateGameState();

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Raylib.BLACK);
                DrawEndScreen();
                
                Raylib.EndDrawing();
                break;
        }
    }
    /// <summary>
    /// Resets game and starts the main loop of the game
    /// </summary>
    void UpdateGameState(){
        if (Raylib.IsKeyDown(KeyboardKey.KEY_ENTER)) 
        {
            GameReset();
            state = GameState.Play;
        }
    }
    void DrawStartScreen(){
        float titleFontsize = (160 * resize);
        float promptFontsize = (20 * resize);
        Raylib.DrawText("SPACE INVADERS", 
            screenHeight * 0.055f, 
            screenWidth * 0.0625f, 
            titleFontsize, Raylib.BLUE);
        Raylib.DrawText("Press enter to start.",
            screenHeight * 0.74f, 
            screenWidth * 0.18f, 
            promptFontsize, Raylib.GRAY);
    }
    //Game
    void DrawGame(){
        ScoreManager.Instance.DrawScore();
        //Bullets
        foreach (Bullet b in player.playerBullets){
            if (!b.isActive) { continue; }
            sr.Draw(player_bullet, b.pos, b.size);
        }
        foreach(Enemy enemy in formation.enemies){
            foreach (Bullet b in enemy.enemyBullets){
                if (!b.isActive) { continue; }
                sr.Draw(enemy_bullet, b.pos, b.size);

                Raylib.DrawRectangleV(b.pos, b.size, Raylib.RED);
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
        Player();
        Enemy();
        Bullets();
        InputHandler();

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
    /// <summary>
    /// Called at the end of the game (win or lose)
    /// Writes text depending on the game state and restarts game.
    /// </summary>
    void DrawEndScreen(){
        Color color = Raylib.WHITE;
        string text = "";
        string restartText = "Press enter to restart";
        string scoreText = "Final Score:" + ScoreManager.Instance.TotalScore();

        int text_FontSize = (int)(80 * resize);
        int restarttext_FontSize = (int)(25 * resize);
        int scoretext_FontSize = (int)(25 * resize);
        
        if (gameWin){
            text = "You win!";
            color = Raylib.LIME;
        }
        else if (gameLose){
            text = "You lose!";
            color = Raylib.RED;
        }
        int textWidth = Raylib.MeasureText(text, text_FontSize);
        int rt_Width = Raylib.MeasureText(restartText, restarttext_FontSize);
        int st_Width = Raylib.MeasureText(scoreText, scoretext_FontSize);

        //Game result text
        Raylib.DrawText(text, 
            (screenWidth-textWidth)/2, 
            screenHeight * 0.33f, 
            text_FontSize, color);
        //Restart text
        Raylib.DrawText(restartText, 
            (screenWidth-rt_Width)/2,
            screenHeight * 0.42f,
            restarttext_FontSize, Raylib.WHITE);    
        //Score text
        Raylib.DrawText(scoreText,
            (screenWidth-st_Width)/2,
            screenHeight * 0.47f, 
            scoretext_FontSize, Raylib.WHITE);
        }
    //Helper methods
    void CleanUp()
    {
        Raylib.UnloadSound(enemyDeath);
        Raylib.UnloadSound(enemyHit);
        Raylib.UnloadSound(enemyShoot);
        Raylib.UnloadSound(lose);
        Raylib.UnloadSound(playerHit);
        Raylib.UnloadSound(playerShoot);
        Raylib.UnloadSound(shieldHit);
        Raylib.UnloadSound(win);
        Raylib.CloseAudioDevice();
    }
    void Player(){
        if (!player.CanShoot()) { return; }
        Raylib.PlaySound(playerShoot);

        foreach(float X_offset in GetBulletPositions(1, player.rect.width)){
            Bullet bullet = GetOrCreateBullet(player.playerBullets);
            bullet.Reactivate(new(player.pos.X + X_offset, player.pos.Y));
        }
        player.OutOfBounds(screenHeight, screenWidth);
        shield.OutOfBounds(screenHeight, screenWidth);
    }
    void Enemy(){
        formation.Move(screenWidth);

        foreach (Enemy enemy in formation.enemies){
            if (!enemy.CanShoot() || !enemy.isActive) { continue; }
            Raylib.PlaySound(enemyShoot);
            foreach (float X_offset in GetBulletPositions(1, enemy.rect.width)){
                Bullet bullet = GetOrCreateBullet(enemy.enemyBullets);
                bullet.Reactivate(new(enemy.pos.X + X_offset, enemy.pos.Y));
            }
        }
    }
    void Bullets()
    {
        MoveBullets();
        PlayerBulletCollision();
        EnemyBulletCollision();
    }
    void InputHandler(){
        KeyboardKey[] WASDkeys = { KeyboardKey.KEY_W, KeyboardKey.KEY_A, KeyboardKey.KEY_S, KeyboardKey.KEY_D };
        Vector2 mouseSensitivity = Raylib.GetMouseDelta();
        foreach (int key in WASDkeys){
            if (Raylib.IsKeyDown(key)){
                input = InputSystem.keyBoard;
            }
        }
        if(mouseSensitivity.X > 10 || mouseSensitivity.Y > 10){
            input = InputSystem.Mouse;
        } 

        switch (input){
            case InputSystem.keyBoard:
                KeyboardInputs();
                break;
            case InputSystem.Mouse:
                MouseMovement();
                break;
            default:
                input = InputSystem.keyBoard;
                break;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    void KeyboardInputs() {
        if(!player.isActive) { return; }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_W)){
            player.pos.Y -= player.speed;
            shield.pos.Y -= player.speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_S))
        {
            player.pos.Y += player.speed;
            shield.pos.Y += player.speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_D))
        {
            player.pos.X += player.speed;
            shield.pos.X += player.speed;
        }
        if (Raylib.IsKeyDown(KeyboardKey.KEY_A))
        {   
            player.pos.X -= player.speed;
            shield.pos.X -= player .speed;
        }
        Utils.Timer(ref player.fireRate);
        if (Raylib.IsKeyDown(KeyboardKey.KEY_SPACE) && player.fireRate <= 0){
            player.PendingBulletsList++;
            player.fireRate  = 2f;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    void MouseMovement(){
        Raylib.DisableCursor();

        float sensitivity = 0.2f;
        Vector2 mouseDelta = Raylib.GetMouseDelta();
        Vector2 input = new(
            mouseDelta.X * sensitivity,
            mouseDelta.Y * sensitivity);
        player.pos.X += input.X;
        player.pos.Y += input.Y;
        shield.pos.X += input.X;
        shield.pos.Y += input.Y;
    }
    void PlayerBulletCollision(){
        foreach (Bullet b in player.playerBullets)        {
            foreach (Enemy enemy in formation.enemies){
                if (!enemy.isActive) { continue; }
                if (b.CheckCollision(enemy.rect)){
                    enemy.TakeDamage(100);
                    Raylib.PlaySound(enemyHit);
                }
                if (!enemy.isActive){
                    ScoreManager.Instance.OnEnemyDie();
                    Raylib.PlaySound(enemyDeath);
                    enemy.pos = new Vector2(9999, 9999);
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
                    shield.pos = new Vector2(9999, 9999);

                }
                else if (b.CheckCollision(player.rect) && !shield.isActive){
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
    /// <param name="width">Width of a rectangle</param>
    /// <returns>An array of offsets to place bullets on the X-axis. Spaced evenly on the width of the rectangle </returns>
    float[] GetBulletPositions(int bulletAmount, float width){
        float[] offsets = new float[bulletAmount];

        float bulletWidth = Bullet.GetBulletWidth(screenWidth);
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
            bullet = new Bullet()
            {
                size = new(screenHeight * 0.01f, Bullet.GetBulletWidth(screenWidth)),
                speed = screenHeight * 0.011f,
            };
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

        shield = new()
        {
            hp = 50,
            pos = new(screenWidth * 0.475f, screenHeight * 0.84f),
            size = new(screenWidth * 0.05f, screenHeight * 0.011f),
            speed = screenWidth * 0.004f,
            isActive = true,
        };
        player = new()
        {
            hp = 100,
            pos = new(screenWidth * 0.475f, screenHeight * 0.88f),
            size = new(screenWidth * 0.05f, screenHeight * 0.088f),
            speed = screenWidth * 0.004f,
            isActive = true
        };
        formation = new()
        {
            placeX = 0,
            placeY = screenHeight * 0.044f,
            spaceBetween = screenHeight * 0.044f,
            enemySize = screenWidth * 0.05f,
            formationSpeed = screenWidth * 0.002f
        };
        formation.Formation();

        sr = new();

        ScoreManager.Instance.ResetTotalScore();
        ScoreManager.Instance.ResetMultiplier();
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