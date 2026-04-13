import { useState, useRef, useEffect } from 'react';
import { Bot, Send, User, Loader2, Wrench, BarChart2, Trash2 } from 'lucide-react';
import { aiApi, ChatMessage } from '../../features/ai/api/aiApi';

type Tab = 'chat' | 'workorder' | 'analysis';

export default function AiAssistantPage() {
  const [activeTab, setActiveTab] = useState<Tab>('chat');

  // Chat
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [input, setInput] = useState('');
  const [loading, setLoading] = useState(false);
  const bottomRef = useRef<HTMLDivElement>(null);

  // Work order suggestion
  const [woForm, setWoForm] = useState({ equipmentName: '', equipmentType: '', symptoms: '', additionalContext: '' });
  const [woResult, setWoResult] = useState('');
  const [woLoading, setWoLoading] = useState(false);

  // Equipment analysis
  const [eqForm, setEqForm] = useState({ equipmentName: '', equipmentType: '', totalWorkOrders: 0, failuresLastMonth: 0, maintenanceHistory: '' });
  const [eqResult, setEqResult] = useState('');
  const [eqLoading, setEqLoading] = useState(false);

  useEffect(() => { bottomRef.current?.scrollIntoView({ behavior: 'smooth' }); }, [messages]);

  const sendMessage = async () => {
    const text = input.trim();
    if (!text || loading) return;
    const newMessages: ChatMessage[] = [...messages, { role: 'user', content: text }];
    setMessages(newMessages);
    setInput('');
    setLoading(true);
    try {
      const reply = await aiApi.chat(newMessages);
      setMessages(prev => [...prev, { role: 'assistant', content: reply }]);
    } catch {
      setMessages(prev => [...prev, { role: 'assistant', content: 'Sorry, the AI service is temporarily unavailable.' }]);
    } finally {
      setLoading(false);
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); sendMessage(); }
  };

  const suggestWorkOrder = async () => {
    setWoLoading(true);
    setWoResult('');
    try {
      const result = await aiApi.suggestWorkOrder(woForm);
      setWoResult(result);
    } catch {
      setWoResult('Error: Could not generate suggestion.');
    } finally {
      setWoLoading(false);
    }
  };

  const analyzeEquipment = async () => {
    setEqLoading(true);
    setEqResult('');
    try {
      const result = await aiApi.analyzeEquipment(eqForm);
      setEqResult(result);
    } catch {
      setEqResult('Error: Could not complete analysis.');
    } finally {
      setEqLoading(false);
    }
  };

  const tabs: { id: Tab; label: string; icon: React.ReactNode }[] = [
    { id: 'chat',      label: 'Assistant Chat',      icon: <Bot size={16} /> },
    { id: 'workorder', label: 'Work Order Suggestion', icon: <Wrench size={16} /> },
    { id: 'analysis',  label: 'Equipment Analysis',   icon: <BarChart2 size={16} /> },
  ];

  return (
    <div className="flex flex-col h-full gap-4">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">AI Assistant</h1>
        <p className="text-gray-500 text-sm mt-1">Powered by Groq · llama-3.3-70b-versatile</p>
      </div>

      {/* Tabs */}
      <div className="flex gap-2 border-b border-gray-200">
        {tabs.map(tab => (
          <button
            key={tab.id}
            onClick={() => setActiveTab(tab.id)}
            className={`flex items-center gap-2 px-4 py-2 text-sm font-medium border-b-2 transition-colors ${
              activeTab === tab.id
                ? 'border-blue-600 text-blue-600'
                : 'border-transparent text-gray-500 hover:text-gray-700'
            }`}
          >
            {tab.icon}{tab.label}
          </button>
        ))}
      </div>

      {/* Chat Tab */}
      {activeTab === 'chat' && (
        <div className="flex flex-col flex-1 bg-white rounded-xl shadow border border-gray-100 overflow-hidden" style={{ minHeight: 0 }}>
          <div className="flex items-center justify-between px-4 py-3 border-b border-gray-100">
            <span className="text-sm font-medium text-gray-700">GMAO Maintenance Assistant</span>
            {messages.length > 0 && (
              <button onClick={() => setMessages([])} className="text-gray-400 hover:text-red-500 transition-colors" title="Clear chat">
                <Trash2 size={16} />
              </button>
            )}
          </div>

          <div className="flex-1 overflow-y-auto p-4 space-y-4">
            {messages.length === 0 && (
              <div className="flex flex-col items-center justify-center h-full text-center text-gray-400 gap-3">
                <Bot size={48} className="text-blue-200" />
                <div>
                  <p className="font-medium text-gray-500">How can I help you today?</p>
                  <p className="text-sm mt-1">Ask about equipment, work orders, maintenance best practices...</p>
                </div>
                <div className="grid grid-cols-1 gap-2 mt-2 w-full max-w-md">
                  {[
                    'What are signs of bearing failure in rotating equipment?',
                    'How often should I do preventive maintenance on hydraulic systems?',
                    'Help me write a maintenance checklist for a CNC machine.',
                  ].map(suggestion => (
                    <button
                      key={suggestion}
                      onClick={() => { setInput(suggestion); }}
                      className="text-left text-sm px-3 py-2 rounded-lg border border-gray-200 hover:border-blue-300 hover:bg-blue-50 transition-colors text-gray-600"
                    >
                      {suggestion}
                    </button>
                  ))}
                </div>
              </div>
            )}

            {messages.map((msg, i) => (
              <div key={i} className={`flex gap-3 ${msg.role === 'user' ? 'flex-row-reverse' : ''}`}>
                <div className={`w-8 h-8 rounded-full flex items-center justify-center flex-shrink-0 ${
                  msg.role === 'user' ? 'bg-blue-600' : 'bg-gray-100'
                }`}>
                  {msg.role === 'user' ? <User size={14} className="text-white" /> : <Bot size={14} className="text-gray-600" />}
                </div>
                <div className={`max-w-[75%] rounded-2xl px-4 py-2.5 text-sm whitespace-pre-wrap ${
                  msg.role === 'user'
                    ? 'bg-blue-600 text-white rounded-tr-sm'
                    : 'bg-gray-100 text-gray-800 rounded-tl-sm'
                }`}>
                  {msg.content}
                </div>
              </div>
            ))}

            {loading && (
              <div className="flex gap-3">
                <div className="w-8 h-8 rounded-full bg-gray-100 flex items-center justify-center">
                  <Bot size={14} className="text-gray-600" />
                </div>
                <div className="bg-gray-100 rounded-2xl rounded-tl-sm px-4 py-2.5">
                  <Loader2 size={16} className="animate-spin text-gray-400" />
                </div>
              </div>
            )}
            <div ref={bottomRef} />
          </div>

          <div className="p-4 border-t border-gray-100">
            <div className="flex gap-2">
              <textarea
                value={input}
                onChange={e => setInput(e.target.value)}
                onKeyDown={handleKeyDown}
                placeholder="Type a message… (Enter to send, Shift+Enter for new line)"
                rows={1}
                className="flex-1 resize-none rounded-xl border border-gray-200 px-4 py-2.5 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
              />
              <button
                onClick={sendMessage}
                disabled={!input.trim() || loading}
                className="bg-blue-600 hover:bg-blue-700 disabled:opacity-40 text-white rounded-xl px-4 py-2.5 transition-colors"
              >
                <Send size={16} />
              </button>
            </div>
          </div>
        </div>
      )}

      {/* Work Order Suggestion Tab */}
      {activeTab === 'workorder' && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
          <div className="bg-white rounded-xl shadow border border-gray-100 p-6">
            <h2 className="font-semibold text-gray-800 mb-4">Describe the Issue</h2>
            <div className="space-y-4">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Equipment Name</label>
                <input className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  value={woForm.equipmentName} onChange={e => setWoForm(f => ({ ...f, equipmentName: e.target.value }))} placeholder="e.g. CNC Machine #3" />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Equipment Type</label>
                <input className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  value={woForm.equipmentType} onChange={e => setWoForm(f => ({ ...f, equipmentType: e.target.value }))} placeholder="e.g. CNC Milling Machine" />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Symptoms / Problem Description</label>
                <textarea rows={4} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
                  value={woForm.symptoms} onChange={e => setWoForm(f => ({ ...f, symptoms: e.target.value }))} placeholder="Describe what you observe: unusual noise, vibration, error codes..." />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Additional Context (optional)</label>
                <textarea rows={2} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
                  value={woForm.additionalContext} onChange={e => setWoForm(f => ({ ...f, additionalContext: e.target.value }))} placeholder="Last maintenance date, operating conditions..." />
              </div>
              <button onClick={suggestWorkOrder} disabled={woLoading || !woForm.symptoms}
                className="w-full bg-blue-600 hover:bg-blue-700 disabled:opacity-40 text-white rounded-lg py-2.5 text-sm font-medium transition-colors flex items-center justify-center gap-2">
                {woLoading ? <><Loader2 size={16} className="animate-spin" /> Generating...</> : <><Wrench size={16} /> Generate Work Order</>}
              </button>
            </div>
          </div>

          <div className="bg-white rounded-xl shadow border border-gray-100 p-6">
            <h2 className="font-semibold text-gray-800 mb-4">AI Suggestion</h2>
            {woResult ? (
              <pre className="text-sm text-gray-700 whitespace-pre-wrap font-mono bg-gray-50 rounded-lg p-4 overflow-auto">{woResult}</pre>
            ) : (
              <div className="flex flex-col items-center justify-center h-48 text-gray-400">
                <Wrench size={40} className="text-gray-200 mb-3" />
                <p className="text-sm">Fill in the form and click Generate to get AI suggestions</p>
              </div>
            )}
          </div>
        </div>
      )}

      {/* Equipment Analysis Tab */}
      {activeTab === 'analysis' && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
          <div className="bg-white rounded-xl shadow border border-gray-100 p-6">
            <h2 className="font-semibold text-gray-800 mb-4">Equipment Data</h2>
            <div className="space-y-4">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Equipment Name</label>
                <input className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  value={eqForm.equipmentName} onChange={e => setEqForm(f => ({ ...f, equipmentName: e.target.value }))} placeholder="e.g. Hydraulic Press HP-200" />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Equipment Type</label>
                <input className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  value={eqForm.equipmentType} onChange={e => setEqForm(f => ({ ...f, equipmentType: e.target.value }))} placeholder="e.g. Hydraulic Press" />
              </div>
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Total Work Orders</label>
                  <input type="number" min={0} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                    value={eqForm.totalWorkOrders} onChange={e => setEqForm(f => ({ ...f, totalWorkOrders: parseInt(e.target.value) || 0 }))} />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Failures Last Month</label>
                  <input type="number" min={0} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                    value={eqForm.failuresLastMonth} onChange={e => setEqForm(f => ({ ...f, failuresLastMonth: parseInt(e.target.value) || 0 }))} />
                </div>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Maintenance History (optional)</label>
                <textarea rows={4} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none"
                  value={eqForm.maintenanceHistory} onChange={e => setEqForm(f => ({ ...f, maintenanceHistory: e.target.value }))}
                  placeholder="Recent interventions, replaced parts, observed issues..." />
              </div>
              <button onClick={analyzeEquipment} disabled={eqLoading || !eqForm.equipmentName}
                className="w-full bg-blue-600 hover:bg-blue-700 disabled:opacity-40 text-white rounded-lg py-2.5 text-sm font-medium transition-colors flex items-center justify-center gap-2">
                {eqLoading ? <><Loader2 size={16} className="animate-spin" /> Analyzing...</> : <><BarChart2 size={16} /> Analyze Equipment</>}
              </button>
            </div>
          </div>

          <div className="bg-white rounded-xl shadow border border-gray-100 p-6">
            <h2 className="font-semibold text-gray-800 mb-4">AI Analysis Report</h2>
            {eqResult ? (
              <pre className="text-sm text-gray-700 whitespace-pre-wrap bg-gray-50 rounded-lg p-4 overflow-auto">{eqResult}</pre>
            ) : (
              <div className="flex flex-col items-center justify-center h-48 text-gray-400">
                <BarChart2 size={40} className="text-gray-200 mb-3" />
                <p className="text-sm">Enter equipment data and click Analyze to get a health report</p>
              </div>
            )}
          </div>
        </div>
      )}
    </div>
  );
}
