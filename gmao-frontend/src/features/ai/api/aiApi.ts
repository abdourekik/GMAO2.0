import apiClient from '../../../lib/api/apiClient';

export interface ChatMessage {
  role: 'user' | 'assistant';
  content: string;
}

export interface WorkOrderSuggestionRequest {
  equipmentName: string;
  equipmentType: string;
  symptoms: string;
  additionalContext?: string;
}

export interface EquipmentAnalysisRequest {
  equipmentName: string;
  equipmentType: string;
  totalWorkOrders: number;
  failuresLastMonth: number;
  maintenanceHistory?: string;
}

export const aiApi = {
  chat: async (messages: ChatMessage[], systemPrompt?: string) => {
    const res = await apiClient.post<{ reply: string }>('/ai/ai/chat', { messages, systemPrompt });
    return res.data.reply;
  },

  suggestWorkOrder: async (req: WorkOrderSuggestionRequest) => {
    const res = await apiClient.post<{ suggestion: string }>('/ai/ai/suggest-workorder', req);
    return res.data.suggestion;
  },

  analyzeEquipment: async (req: EquipmentAnalysisRequest) => {
    const res = await apiClient.post<{ analysis: string }>('/ai/ai/analyze-equipment', req);
    return res.data.analysis;
  },
};
