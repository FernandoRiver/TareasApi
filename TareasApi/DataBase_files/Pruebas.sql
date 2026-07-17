/* Datos para pruebas */
INSERT INTO Task(Titulo,Descripcion,PrioridadId,EstatusId,UsuarioResponsableId,FechaInicio,FechaLimite)
VALUES ('Tarea de prueba #01','Lorem ipsum dolor sit amet, consectetur adipiscing elit. Suspendisse ultrices, felis vitae lacinia posuere, ipsum neque condimentum lacus sodales sed.',1,1,1,GETDATE(),DATEADD(DAY,5,GETDATE())),
('Tarea de prueba #02','Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed blandit feugiat purus a tincidunt. Fusce quis iaculis mi. Donec congue fermentum gravida.',2,1,1,GETDATE(),DATEADD(DAY,4,GETDATE())),
('Tarea de prueba #03','Lorem ipsum dolor sit amet, consectetur adipiscing elit. Mauris et ipsum quis orci laoreet feugiat. Sed euismod porta purus, ut bibendum ex cras amet.',2,1,1,GETDATE(),DATEADD(DAY,1,GETDATE())),
('Tarea de prueba #04','Lorem ipsum dolor sit amet, consectetur adipiscing elit. Nam gravida erat sed congue rhoncus. Quisque pellentesque, velit et congue lacinia, risus eu.',3,1,1,GETDATE(),DATEADD(DAY,0,GETDATE())),
('Tarea de prueba #05','Lorem ipsum dolor sit amet, consectetur adipiscing elit. Praesent enim eros, tristique et aliquet id, maximus sed eros. Lorem ipsum dolor sit vivamus.',1,3,1,GETDATE(),DATEADD(DAY,-1,GETDATE())),
('Tarea de prueba #06','Lorem ipsum dolor sit amet, consectetur adipiscing elit. Proin aliquam, nunc non tristique tincidunt, diam tortor tempor neque, quis fringilla tellus.',2,1,1,GETDATE(),DATEADD(DAY,-2,GETDATE())),
('Tarea de prueba #07','Lorem ipsum dolor sit amet, consectetur adipiscing elit. Duis scelerisque nibh non quam commodo, in fermentum sem tincidunt. Donec tincidunt eleifend.',3,1,1,GETDATE(),DATEADD(DAY,-3,GETDATE())),
('Tarea de prueba #08','Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed ac ex ut diam commodo pellentesque. Sed facilisis egestas magna at congue nullam sodales.',3,3,1,DATEADD(DAY,1,GETDATE()),DATEADD(DAY,1,GETDATE()));

/* SP para tareas pendientes y vencidas */
exec sp_GetPendingTasks;
