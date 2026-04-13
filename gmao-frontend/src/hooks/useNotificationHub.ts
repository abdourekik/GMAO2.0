import { useEffect, useRef, useState } from 'react';
import * as signalR from '@microsoft/signalr';

export function useNotificationHub(token: string | null) {
  const connectionRef = useRef<signalR.HubConnection | null>(null);
  const [unreadCount, setUnreadCount] = useState(0);
  const [lastNotification, setLastNotification] = useState<any>(null);

  useEffect(() => {
    if (!token) return;

    const connection = new signalR.HubConnectionBuilder()
      .withUrl('/signalr/hubs/notifications', {
        accessTokenFactory: () => token,
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    connection.on('ReceiveNotification', (notification) => {
      setLastNotification(notification);
      // Increment count optimistically
      setUnreadCount(prev => prev + 1);
    });

    connection.on('UnreadCountUpdated', (count: number) => {
      setUnreadCount(count);
    });

    connection.start()
      .then(() => console.log('[SignalR] Connected to notification hub'))
      .catch(err => console.warn('[SignalR] Connection failed:', err));

    connectionRef.current = connection;

    return () => {
      connection.stop();
    };
  }, [token]);

  return { unreadCount, setUnreadCount, lastNotification };
}
