import { useCallback, useState, type FormEvent } from 'react';
import { Link, Route, useParams } from 'react-router-dom';
import { anonymousHttp, http } from '../../shared/http/client';
import { describe } from '../../shared/errors/messages';
import { Button } from '../../shared/ui';
import { useResource } from '../../shared/hooks/useResource';
import { RequireModuleOperation, useModulePermissions } from '../../session';
import { useAporteDePortada } from '../../platform/homeState';
import type { ModuleNavigation } from '../../layout/navigation';
import type { HomeSection } from '../../platform/homeSections';
import '../../shared/ui/editorial.css';

type Article={ id:string; version:number; question:string; answer:string; published:boolean; hasDraft:boolean };
type Answer={status:string;answer:string;article:Article|null;suggestions:Article[]};
const publicList=()=>anonymousHttp.get<Article[]>('/assistant/articles');
export function HelpPage(){
  const load=useCallback(publicList,[]);const {state}=useResource(load,'consultar las preguntas');
  const [question,setQuestion]=useState('');const [answer,setAnswer]=useState<Answer|null>(null);const [error,setError]=useState('');const [busy,setBusy]=useState(false);
  async function ask(e:FormEvent){e.preventDefault();setBusy(true);setError('');setAnswer(null);try{setAnswer(await anonymousHttp.post<Answer>('/assistant/faq',{question}));}catch(error){setError(describe(error,'consultar la ayuda').message);}finally{setBusy(false);}}
  return <main id="contenido" className="aw-page"><Link to="/">Volver a la tienda</Link><header><p className="aw-eyebrow">Estamos para ayudarte</p><h1>Ayuda de la tienda</h1><p>Respuestas publicadas por nuestro equipo. Encuentra información para comprar, pagar y recoger.</p></header>
    <form className="aw-card aw-stack" onSubmit={e=>void ask(e)}><label>¿Qué necesitas saber?<input className="ui-input" value={question} onChange={e=>setQuestion(e.target.value)} required maxLength={500} placeholder="Por ejemplo: ¿Cómo recojo mi pedido?" /></label><Button type="submit" loading={busy}>Consultar</Button></form>
    {error&&<p role="alert">{error}</p>}{answer&&<section className="aw-card aw-stack" aria-live="polite"><h2>{answer.article?.question??'Sobre tu consulta'}</h2><p className="aw-copy">{answer.answer}</p>{answer.article&&<Link to={`/ayuda/${answer.article.id}`}>Ver respuesta publicada</Link>}{answer.suggestions.length>0&&<><h3>Preguntas relacionadas</h3>{answer.suggestions.map(a=><Link key={a.id} to={`/ayuda/${a.id}`}>{a.question}</Link>)}</>}</section>}
    <section className="aw-stack"><h2>Preguntas frecuentes</h2>{state.status==='loading'&&<p role="status">Cargando respuestas…</p>}{(state.status==='error'||state.status==='forbidden')&&<p role="alert">No pudimos cargar las preguntas. Vuelve a intentarlo.</p>}{state.status==='ready'&&(state.data.length?state.data.map(a=><details className="aw-card" key={a.id}><summary>{a.question}</summary><p className="aw-copy">{a.answer}</p><Link to={`/ayuda/${a.id}`}>Abrir respuesta</Link></details>):<p>Estamos preparando las respuestas. Contacta con la tienda para resolver tu consulta.</p>)}</section></main>;
}
function HelpArticle(){const {id=''}=useParams();const load=useCallback(()=>anonymousHttp.get<Article>(`/assistant/articles/${id}`),[id]);const {state}=useResource(load,'consultar esta respuesta');return <main id="contenido" className="aw-page"><Link to="/ayuda">Todas las preguntas</Link>{state.status==='ready'?<article className="aw-card"><h1>{state.data.question}</h1><p className="aw-copy">{state.data.answer}</p></article>:<p role="status">{state.status==='loading'?'Cargando respuesta…':'Esta respuesta no está disponible.'}</p>}</main>;}
export function HelpAdmin(){
  const [revision,setRevision]=useState(0);const load=useCallback(()=>http.get<Article[]>('/admin/assistant/articles'),[revision]);const {state}=useResource(load,'cargar las respuestas');
  const [editing,setEditing]=useState<Article|null>(null);const [question,setQuestion]=useState('');const [answer,setAnswer]=useState('');const [message,setMessage]=useState('');const [busy,setBusy]=useState(false);
  const permissions=useModulePermissions();const canEdit=permissions.hasOperation('assistant','edit');const canPublish=permissions.hasOperation('assistant','publish');
  function select(a:Article|null){setEditing(a);setQuestion(a?.question??'');setAnswer(a?.answer??'');setMessage('');}
  async function save(e:FormEvent){e.preventDefault();setBusy(true);setMessage('');try{await http.put(`/admin/assistant/articles/${editing?.id??crypto.randomUUID()}`,{question,answer,expectedVersion:editing?.version??0});select(null);setRevision(n=>n+1);setMessage('Borrador guardado. Publícalo cuando esté listo para la tienda.');}catch(error){setMessage(describe(error,'guardar la respuesta').message);}finally{setBusy(false);}}
  async function publish(a:Article,withdraw=false){setBusy(true);setMessage('');try{await http.post(`/admin/assistant/articles/${a.id}/${withdraw?'withdraw':'publish'}`,{expectedVersion:a.version});select(null);setRevision(n=>n+1);setMessage(withdraw?'Respuesta retirada de la tienda.':'Respuesta publicada en la tienda.');}catch(error){setMessage(describe(error,'cambiar la publicación').message);}finally{setBusy(false);}}
  return <div className="aw-page"><header><p className="aw-eyebrow">Asistente</p><h1>Preguntas y respuestas</h1><p>Escribe respuestas claras para tus clientes. Los borradores permanecen privados hasta que los publiques.</p><Link to="/ayuda">Ver la ayuda de la tienda</Link></header>{message&&<p role="status">{message}</p>}
    {canEdit&&<form className="aw-card aw-stack" onSubmit={e=>void save(e)}><h2>{editing?'Editar respuesta':'Nueva pregunta'}</h2><label>Pregunta<input className="ui-input" required maxLength={500} value={question} onChange={e=>setQuestion(e.target.value)} /></label><label>Respuesta<textarea className="ui-input" rows={6} required maxLength={10000} value={answer} onChange={e=>setAnswer(e.target.value)} /></label><div className="aw-actions"><Button type="submit" loading={busy}>Guardar borrador</Button>{editing&&<Button type="button" variant="secondary" onClick={()=>select(null)}>Cancelar edición</Button>}</div></form>}
    {state.status==='loading'&&<p role="status">Cargando preguntas…</p>}{(state.status==='error'||state.status==='forbidden')&&<p role="alert">No se pudieron cargar las preguntas.</p>}{state.status==='ready'&&(state.data.length?state.data.map(a=><article className="aw-card aw-stack" key={a.id}><div><span className="aw-badge">{a.published?'Publicada':'Privada'}{a.hasDraft&&' · Borrador'}</span><h2>{a.question}</h2></div><p className="aw-copy">{a.answer}</p><div className="aw-actions">{canEdit&&<Button disabled={busy} variant="secondary" onClick={()=>select(a)}>Editar</Button>}{canPublish&&a.hasDraft&&<Button disabled={busy} onClick={()=>void publish(a)}>Publicar respuesta</Button>}{canPublish&&a.published&&<Button disabled={busy} variant="secondary" onClick={()=>void publish(a,true)}>Retirar de la tienda</Button>}</div></article>):<p>No hay preguntas todavía. Añade la primera respuesta.</p>)}</div>;
}
function HelpHome(){useAporteDePortada('con-contenido');return <section className="aw-card"><h2>¿Tienes una pregunta?</h2><p>Consulta la ayuda y las respuestas de la tienda.</p><Link to="/ayuda">Encontrar una respuesta</Link></section>;}
export const assistantHome:HomeSection={moduleCode:'assistant',Component:HelpHome};
export const assistantNavigation:ModuleNavigation={moduleCode:'assistant',group:'Atención',items:[{to:'/admin/asistente',label:'Preguntas y respuestas',minimumRole:'editor',operation:'read'}]};
export const assistantAdminRoutes=<Route element={<RequireModuleOperation module="assistant" operation="read"/>}><Route path="asistente" element={<HelpAdmin/>}/></Route>;
export const assistantPublicRoutes=<><Route path="ayuda" element={<HelpPage/>}/><Route path="ayuda/:id" element={<HelpArticle/>}/></>;

export { assistantAuditEntityVocabulary } from './auditEntityVocabulary';
