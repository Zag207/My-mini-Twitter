namespace MyTwitter.Domain;

// Подписки
//TODO: Создать конфигурацию со связями обязательно
public class Follow
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid FollowerId { get; set; }
    public Guid FolloweeId { get; set; }
    
    public User? Follower { get; set; }
    public User? Followee { get; set; }
}