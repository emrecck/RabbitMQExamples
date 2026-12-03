using RabbitMQ.Consumer;

#region PointToPointDesign  

// await MessageDesignsTool.PointToPointDesign();

#endregion

#region PublishSubscribeDesign

//await MessageDesignsTool.PublishSubscribeDesign();

#endregion

#region RequestReplyDesign

await MessageDesignsTool.RequestReplyDesign();

#endregion


Console.Read();