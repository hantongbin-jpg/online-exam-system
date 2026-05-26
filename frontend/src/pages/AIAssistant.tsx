import React, { useState, useRef, useEffect } from 'react';
import { Input, Button, Card, message, Select, Spin } from 'antd';
import { SendOutlined, RobotOutlined, UserOutlined } from '@ant-design/icons';
import { aiService, subjectService } from '../services/auth';
import type { AIResponse } from '../types';

const { TextArea } = Input;

interface Message {
  role: 'user' | 'assistant';
  content: string;
}

const AIAssistant: React.FC = () => {
  const [messages, setMessages] = useState<Message[]>([]);
  const [inputValue, setInputValue] = useState('');
  const [loading, setLoading] = useState(false);
  const [subjects, setSubjects] = useState<{ id: number; name: string }[]>([]);
  const [selectedSubject, setSelectedSubject] = useState<number | undefined>();
  const messagesEndRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const fetchSubjects = async () => {
      try {
        const data = await subjectService.getAllSubjects();
        setSubjects(data);
      } catch (error) {
        console.error('获取学科列表失败:', error);
      }
    };
    fetchSubjects();
  }, []);

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  const handleSend = async () => {
    if (!inputValue.trim()) {
      message.warning('请输入问题');
      return;
    }

    const userMessage: Message = { role: 'user', content: inputValue };
    setMessages((prev) => [...prev, userMessage]);
    setInputValue('');
    setLoading(true);

    try {
      const response: AIResponse = await aiService.askQuestion(inputValue, selectedSubject);
      const assistantMessage: Message = {
        role: 'assistant',
        content: response.success ? response.answer : response.errorMessage || '抱歉，我无法回答这个问题。',
      };
      setMessages((prev) => [...prev, assistantMessage]);
    } catch (error) {
      message.error('AI服务暂时不可用');
    } finally {
      setLoading(false);
    }
  };

  const handleKeyPress = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      handleSend();
    }
  };

  const handleGetStudyAdvice = async () => {
    setLoading(true);
    try {
      const response: AIResponse = await aiService.getStudyAdvice(selectedSubject);
      if (response.success) {
        setMessages((prev) => [
          ...prev,
          { role: 'user', content: '获取学习建议' },
          { role: 'assistant', content: response.answer },
        ]);
      }
    } catch (error) {
      message.error('获取学习建议失败');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <h2 style={{ marginBottom: 16 }}>AI智能助手</h2>

      <Card style={{ marginBottom: 16 }}>
        <div style={{ display: 'flex', gap: 16, alignItems: 'center' }}>
          <span>选择学科：</span>
          <Select
            style={{ width: 200 }}
            placeholder="选择学科（可选）"
            allowClear
            value={selectedSubject}
            onChange={setSelectedSubject}
            options={subjects.map((s) => ({ label: s.name, value: s.id }))}
          />
          <Button onClick={handleGetStudyAdvice} loading={loading}>
            获取学习建议
          </Button>
        </div>
      </Card>

      <div className="ai-chat-container">
        <Card className="ai-messages" bodyStyle={{ padding: 0 }}>
          <div style={{ padding: 16, minHeight: 400 }}>
            {messages.length === 0 && (
              <div style={{ textAlign: 'center', color: '#999', padding: '40px 0' }}>
                <RobotOutlined style={{ fontSize: 48, marginBottom: 16 }} />
                <p>你好！我是AI学习助手，有什么可以帮你的吗？</p>
                <p>你可以问我学习问题、获取学习建议，或者让我解释题目。</p>
              </div>
            )}

            {messages.map((msg, index) => (
              <div
                key={index}
                className={`ai-message ${msg.role}`}
                style={{
                  display: 'flex',
                  justifyContent: msg.role === 'user' ? 'flex-end' : 'flex-start',
                  marginBottom: 16,
                }}
              >
                {msg.role === 'assistant' && (
                  <RobotOutlined style={{ marginRight: 8, fontSize: 20 }} />
                )}
                <div
                  style={{
                    background: msg.role === 'user' ? '#1890ff' : '#f0f0f0',
                    color: msg.role === 'user' ? '#fff' : '#333',
                    padding: '8px 12px',
                    borderRadius: 8,
                    maxWidth: '70%',
                    whiteSpace: 'pre-wrap',
                  }}
                >
                  {msg.content}
                </div>
                {msg.role === 'user' && (
                  <UserOutlined style={{ marginLeft: 8, fontSize: 20 }} />
                )}
              </div>
            ))}

            {loading && (
              <div style={{ textAlign: 'center', padding: 16 }}>
                <Spin />
              </div>
            )}

            <div ref={messagesEndRef} />
          </div>
        </Card>

        <div className="ai-input-area">
          <TextArea
            value={inputValue}
            onChange={(e) => setInputValue(e.target.value)}
            onKeyPress={handleKeyPress}
            placeholder="输入你的问题..."
            autoSize={{ minRows: 1, maxRows: 4 }}
            style={{ flex: 1 }}
          />
          <Button
            type="primary"
            icon={<SendOutlined />}
            onClick={handleSend}
            loading={loading}
          >
            发送
          </Button>
        </div>
      </div>
    </div>
  );
};

export default AIAssistant;
