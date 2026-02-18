using Notifications.Console.Abstractions;
using Notifications.Console.Implementations;

// Criando os renderers para diferentes plataformas
IPlatformRenderer web = new WebRenderer();
IPlatformRenderer mobile = new MobileRenderer();
IPlatformRenderer desktop = new DesktopRenderer();

System.Console.WriteLine("=== Testando Notificações de Texto ===\n");

Notification n1 = new TextNotification(web, "Novo Pedido", "Você tem um novo pedido");
Notification n2 = new TextNotification(mobile, "Mensagem", "Você recebeu uma nova mensagem");
Notification n3 = new TextNotification(desktop, "Sistema", "Atualização disponível");

n1.Send();
n2.Send();
n3.Send();

System.Console.WriteLine("\n=== Testando Notificações com Imagem ===\n");

Notification n4 = new ImageNotification(web, "Promoção", "50% OFF em todos os produtos", "promo.jpg");
Notification n5 = new ImageNotification(mobile, "Nova Foto", "Alguém postou uma foto", "photo.png");
Notification n6 = new ImageNotification(desktop, "Wallpaper", "Novo papel de parede disponível", "wallpaper.jpg");

n4.Send();
n5.Send();
n6.Send();

System.Console.WriteLine("\n=== Testando Notificações com Vídeo ===\n");

Notification n7 = new VideoNotification(web, "Tutorial", "Como usar o sistema", "tutorial.mp4");
Notification n8 = new VideoNotification(mobile, "Story", "Novo story disponível", "story.mp4");
Notification n9 = new VideoNotification(desktop, "Demonstração", "Demonstração do produto", "demo.avi");

n7.Send();
n8.Send();
n9.Send();

System.Console.WriteLine("\n=== Teste de Múltiplas Notificações na Mesma Plataforma ===\n");

Notification n10 = new TextNotification(web, "Alerta", "Sua sessão expirará em breve");
Notification n11 = new ImageNotification(web, "Banner", "Confira nossas novidades", "banner.gif");
Notification n12 = new VideoNotification(web, "Anúncio", "Lançamento do novo produto", "ad.mp4");

n10.Send();
n11.Send();
n12.Send();

System.Console.WriteLine("\n=== Teste de Notificações Urgentes (Mobile) ===\n");

Notification n13 = new TextNotification(mobile, "⚠️ URGENTE", "Seu cartão foi bloqueado por segurança");
Notification n14 = new TextNotification(mobile, "🔔 Lembrete", "Reunião em 15 minutos");
Notification n15 = new ImageNotification(mobile, "📸 Captura", "Screenshot salva com sucesso", "screenshot.png");

n13.Send();
n14.Send();
n15.Send();

System.Console.WriteLine("\n=== Teste de Notificações do Sistema (Desktop) ===\n");

Notification n16 = new TextNotification(desktop, "Backup", "Backup concluído com sucesso");
Notification n17 = new ImageNotification(desktop, "Erro", "Falha ao conectar ao servidor", "error.png");
Notification n18 = new VideoNotification(desktop, "Gravação", "Screencast salvo", "recording.mkv");

n16.Send();
n17.Send();
n18.Send();

System.Console.WriteLine("\n=== Teste de Notificações de Rede Social (Web) ===\n");

Notification n19 = new TextNotification(web, "Curtida", "João curtiu sua foto");
Notification n20 = new ImageNotification(web, "Comentário", "Maria comentou no seu post", "comment-thumb.jpg");
Notification n21 = new VideoNotification(web, "Live", "Seu amigo está ao vivo agora", "live-stream.mp4");
Notification n22 = new TextNotification(web, "Seguidor", "Você ganhou 10 novos seguidores");

n19.Send();
n20.Send();
n21.Send();
n22.Send();

System.Console.WriteLine("\n=== Teste de Notificações de E-commerce (Todas as Plataformas) ===\n");

Notification n23 = new TextNotification(web, "Carrinho", "Você tem itens no carrinho");
Notification n24 = new ImageNotification(mobile, "Promoção Relâmpago", "Flash Sale - 2 horas restantes", "flash-sale.jpg");
Notification n25 = new VideoNotification(desktop, "Produto", "Veja o produto em ação", "product-demo.mp4");
Notification n26 = new TextNotification(mobile, "Entrega", "Seu pedido #12345 saiu para entrega");
Notification n27 = new ImageNotification(web, "Avaliação", "Avalie sua compra", "rating.png");

n23.Send();
n24.Send();
n25.Send();
n26.Send();
n27.Send();

System.Console.WriteLine("\n=== Teste de Diferentes Formatos de Arquivo ===\n");

Notification n28 = new ImageNotification(web, "Foto", "Imagem JPEG", "image.jpeg");
Notification n29 = new ImageNotification(mobile, "Ícone", "Arquivo PNG", "icon.png");
Notification n30 = new ImageNotification(desktop, "Animação", "GIF animado", "animation.gif");
Notification n31 = new VideoNotification(web, "Vídeo MP4", "Formato mais comum", "video.mp4");
Notification n32 = new VideoNotification(mobile, "Vídeo MOV", "Formato Apple", "video.mov");
Notification n33 = new VideoNotification(desktop, "Vídeo AVI", "Formato legado", "video.avi");

n28.Send();
n29.Send();
n30.Send();
n31.Send();
n32.Send();
n33.Send();

System.Console.WriteLine("\n=== Teste Completo! ===");
System.Console.WriteLine($"Total de notificações enviadas: 33\n");


